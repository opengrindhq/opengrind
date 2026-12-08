function isTransformable(s, t) {
    const pos = Array.from({ length: 10 }, () => []);
    for (let i = 0; i < s.length; i++) pos[s.charCodeAt(i) - 48].push(i);
    const used = new Array(10).fill(0);
    for (let i = 0; i < t.length; i++) {
        const d = t.charCodeAt(i) - 48;
        if (used[d] === pos[d].length) return false;
        const p = pos[d][used[d]];
        for (let smaller = 0; smaller < d; smaller++) {
            if (used[smaller] < pos[smaller].length && pos[smaller][used[smaller]] < p) return false;
        }
        used[d]++;
    }
    return true;
}
