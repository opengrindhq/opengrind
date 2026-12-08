function shortestBeautifulSubstring(s, k) {
    const ones = [];
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "1") ones.push(i);
    }
    let best = null;
    for (let t = 0; t + k - 1 < ones.length; t++) {
        // The candidate runs from the first one of this window to its last one.
        const cand = s.slice(ones[t], ones[t + k - 1] + 1);
        if (best === null || cand.length < best.length || (cand.length === best.length && cand < best)) {
            best = cand;
        }
    }
    return best === null ? "" : best;
}
