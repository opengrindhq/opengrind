function stringWithoutAaaOrBbb(a, b) {
    const out = [];
    while (a > 0 || b > 0) {
        const bigger = a >= b ? 'a' : 'b'; // level piles: a goes first
        let pick = bigger;
        const n = out.length;
        // The last two letters are both this one: it waits, and the other letter goes in.
        if (n >= 2 && out[n - 1] === bigger && out[n - 2] === bigger) {
            pick = bigger === 'a' ? 'b' : 'a';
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
