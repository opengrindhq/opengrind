function sortAlternating(s) {
    const lower = [], upper = [];
    for (const c of s) {
        if (c >= 'a' && c <= 'z') lower.push(c);
        else upper.push(c);
    }
    lower.sort();
    upper.sort();
    let out = '';
    let i = 0;
    while (i < lower.length && i < upper.length) {
        out += lower[i] + upper[i];
        i++;
    }
    out += lower.slice(i).join('') + upper.slice(i).join('');
    return out;
}
