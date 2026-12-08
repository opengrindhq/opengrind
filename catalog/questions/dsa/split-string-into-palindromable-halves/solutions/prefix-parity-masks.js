function canSplit(s) {
    const bits = (x) => { let c = 0; while (x) { x &= x - 1; c++; } return c; };
    let total = 0;
    for (let i = 0; i < s.length; i++) total ^= 1 << (s.charCodeAt(i) - 97);
    let prefix = 0;
    for (let cut = 1; cut < s.length; cut++) {
        prefix ^= 1 << (s.charCodeAt(cut - 1) - 97);
        const suffix = total ^ prefix;
        if (bits(prefix) <= 2 && bits(suffix) <= 2) return true;
    }
    return false;
}
