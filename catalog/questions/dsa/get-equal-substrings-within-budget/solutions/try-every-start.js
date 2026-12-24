function equalSubstring(s, t, maxCost) {
    let best = 0;
    for (let start = 0; start < s.length; start++) {
        let total = 0;
        for (let end = start; end < s.length; end++) {
            const cost = Math.abs(s.charCodeAt(end) - t.charCodeAt(end));
            total += cost;
            if (total > maxCost) break;
            const length = end - start + 1;
            best = Math.max(best, length);
        }
    }
    return best;
}
