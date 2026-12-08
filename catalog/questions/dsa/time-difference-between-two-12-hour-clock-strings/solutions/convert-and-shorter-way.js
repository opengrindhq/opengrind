function toMinutes(text) {
    const suffix = text.slice(-2);
    const body = text.slice(0, -2);
    const colon = body.indexOf(":");
    const hour = parseInt(colon < 0 ? body : body.slice(0, colon), 10);
    const minute = colon < 0 ? 0 : parseInt(body.slice(colon + 1), 10);
    return (hour % 12 + (suffix === "pm" ? 12 : 0)) * 60 + minute;
}

function timeDifference(first, second) {
    const gap = ((toMinutes(second) - toMinutes(first)) % 1440 + 1440) % 1440;
    const hours = String(Math.floor(gap / 60)).padStart(2, "0");
    const minutes = String(gap % 60).padStart(2, "0");
    return hours + ":" + minutes;
}
