function maximumGain(s, x, y) {
    // Strip the pair worth more first. Then strip the other pair from what is left.
    const rest = [];
    let gained, more;
    if (x >= y) {
        gained = strip(s, "a", "b", x, rest);
        more = strip(rest, "b", "a", y, []);
    } else {
        gained = strip(s, "b", "a", y, rest);
        more = strip(rest, "a", "b", x, []);
    }
    return gained + more;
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
