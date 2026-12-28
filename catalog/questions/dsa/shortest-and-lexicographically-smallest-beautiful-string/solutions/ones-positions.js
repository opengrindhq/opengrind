function shortestBeautifulSubstring(s, k) {
    const ones = [];
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "1") ones.push(i);
    }
    let best = "";
    for (let t = 0; t + k - 1 < ones.length; t++) {
        // The candidate runs from the first one of this group to its last one.
        const first = ones[t];
        const last = ones[t + k - 1];
        const cand = s.slice(first, last + 1);
        const size = cand.length;
        if (best === "" || size < best.length || (size === best.length && cand < best)) {
            best = cand;
        }
    }
    return best;
}
