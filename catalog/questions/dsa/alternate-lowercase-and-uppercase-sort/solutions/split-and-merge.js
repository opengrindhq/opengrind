function splitAndSort(s, low, up) {
    for (const c of s) {
        if (c >= 'a' && c <= 'z') low.push(c);
        else up.push(c);
    }
    low.sort();
    up.sort();
}

function sortAlternating(s) {
    const lower = [], upper = [];
    splitAndSort(s, lower, upper);

    const out = [];
    let i = 0;
    while (i < lower.length && i < upper.length) {
        out.push(lower[i]);
        out.push(upper[i]);
        i++;
    }
    // At most one of these two loops runs: one list is already used up.
    while (i < lower.length) out.push(lower[i++]);
    while (i < upper.length) out.push(upper[i++]);
    return out.join('');
}
