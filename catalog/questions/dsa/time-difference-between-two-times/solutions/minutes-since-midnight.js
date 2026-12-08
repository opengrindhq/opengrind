function timeDifference(times) {
    const dash = times.indexOf('-');
    const start = toMinutes(times.slice(0, dash));
    const end = toMinutes(times.slice(dash + 1));
    return ((end - start) % 1440 + 1440) % 1440 / 60;
}

function toMinutes(text) {
    const colon = text.indexOf(':');
    let hour = parseInt(text.slice(0, colon), 10) % 12;
    const minute = parseInt(text.slice(colon + 1, colon + 3), 10);
    if (text[text.length - 2] === 'p') hour += 12;
    return hour * 60 + minute;
}
