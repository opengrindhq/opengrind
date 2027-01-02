function timeDifference(times) {
    const dash = times.indexOf('-');
    const start = toMinutes(times.slice(0, dash));
    const end = toMinutes(times.slice(dash + 1));
    const gap = end - start;
    // An end before the start is on the next day. The remainder adds that day.
    // % keeps a minus sign here, so add 1440 and take it again.
    const forward = (gap % 1440 + 1440) % 1440;
    return forward / 60;
}

function toMinutes(text) {
    const colon = text.indexOf(':');
    // 12 begins each half of the day, so it counts as 0.
    let hour = parseInt(text.slice(0, colon), 10) % 12;
    const minute = parseInt(text.slice(colon + 1, colon + 3), 10);
    if (text[text.length - 2] === 'p') hour += 12;
    const total = hour * 60 + minute;
    return total;
}
