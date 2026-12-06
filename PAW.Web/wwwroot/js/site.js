const exchangeRateUrl = "https://api.hacienda.go.cr/indicadores/tc";
const exchangeRateBackupUrl = "/ExchangeRate/Get";
const exchangeRateKey = "paw-exchange-rate";
const exchangeRateMinutes = 60;

async function fetchExchangeRate(url) {
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error(response.status);
    }
    return await response.json();
}

async function getExchangeRate() {
    // 1. Cache
    const cached = JSON.parse(localStorage.getItem(exchangeRateKey) || "null");
    if (cached && Date.now() - cached.savedAt < exchangeRateMinutes * 60 * 1000) {
        return cached.data;
    }

    // 2. Hacienda
    let data;
    try {
        data = await fetchExchangeRate(exchangeRateUrl);
    } catch {
        data = await fetchExchangeRate(exchangeRateBackupUrl);
    }

    // 3. Guardar
    localStorage.setItem(exchangeRateKey, JSON.stringify({ savedAt: Date.now(), data: data }));
    return data;
}

function formatColones(value) {
    return "₡" + Number(value).toLocaleString("es-CR", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

async function loadExchangeRate() {
    const card = document.getElementById("exchange-rate");
    if (!card) {
        return;
    }

    document.getElementById("exchange-rate-title").addEventListener("click", function () {
        card.classList.toggle("collapsed");
    });

    try {
        const data = await getExchangeRate();
        document.getElementById("dolar-compra").innerText = formatColones(data.dolar.compra.valor);
        document.getElementById("dolar-venta").innerText = formatColones(data.dolar.venta.valor);
        document.getElementById("euro-colones").innerText = formatColones(data.euro.colones);
        document.getElementById("exchange-rate-date").innerText = "Actualizado: " + String(data.dolar.venta.fecha).substring(0, 10);
    } catch {
        document.getElementById("exchange-rate-date").innerText = "No disponible";
    }
}

document.addEventListener("DOMContentLoaded", loadExchangeRate);
