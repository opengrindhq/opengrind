function shortestBeautifulSubstring(s, k) {
    const n = s.length;
    let best = "";
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            const cand = s.slice(start, end + 1);
            let count = 0;
            for (const ch of cand) {
                if (ch === "1") count++;
            }
            // Only a substring with exactly k ones counts.
            if (count !== k) continue;
            const size = cand.length;
            if (best === "" || size < best.length || (size === best.length && cand < best)) {
                best = cand;
            }
        }
    }
    return best;
}
