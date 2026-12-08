function stringWithoutAaaOrBbb(a, b) {
    const out = [];
    while (a > 0 || b > 0) {
        let pick = a >= b ? 'a' : 'b';
        const n = out.length;
        // Two of the same letter already at the end: the next one must be the other letter.
        if (n >= 2 && out[n - 1] === pick && out[n - 2] === pick) {
            pick = pick === 'a' ? 'b' : 'a';
        }
        if (pick === 'a') {
            a--;
        } else {
            b--;
        }
        out.push(pick);
    }
    return out.join('');
}
