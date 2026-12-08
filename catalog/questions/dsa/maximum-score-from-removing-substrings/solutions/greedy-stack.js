function maximumGain(s, x, y) {
    if (x >= y) {
        const rest = [];
        const gained = strip(s, "a", "b", x, rest);
        return gained + strip(rest.join(""), "b", "a", y, []);
    }
    const rest = [];
    const gained = strip(s, "b", "a", y, rest);
    return gained + strip(rest.join(""), "a", "b", x, []);
}

// Removes each `first` followed by `second` as it is found, left to right; what is left goes into kept.
function strip(chars, first, second, gain, kept) {
    let points = 0;
    for (const ch of chars) {
        if (ch === second && kept.length > 0 && kept[kept.length - 1] === first) {
            kept.pop();
            points += gain;
        } else {
            kept.push(ch);
        }
    }
    return points;
}
