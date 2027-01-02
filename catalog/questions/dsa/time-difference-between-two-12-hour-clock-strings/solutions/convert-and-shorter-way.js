function toMinutes(clock) {
    const suffix = clock.slice(-2);
    const body = clock.slice(0, -2);
    const colon = body.indexOf(":");
    const minute = colon < 0 ? 0 : parseInt(body.slice(colon + 1), 10);
    const hour = parseInt(colon < 0 ? body : body.slice(0, colon), 10) % 12 + (suffix === "pm" ? 12 : 0);
    const total = hour * 60 + minute;
    return total;
}

function timeDifference(first, second) {
    const start = toMinutes(first);
    const finish = toMinutes(second);
    const difference = finish - start;
    const gap = (difference % 1440 + 1440) % 1440;
    const hours = String(Math.floor(gap / 60)).padStart(2, "0");
    const minutes = String(gap % 60).padStart(2, "0");
    return hours + ":" + minutes;
}
