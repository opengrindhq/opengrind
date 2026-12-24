function equalSubstring(s, t, maxCost) {
    let left = 0;
    let total = 0;
    let best = 0;
    for (let right = 0; right < s.length; right++) {
        const cost = Math.abs(s.charCodeAt(right) - t.charCodeAt(right));
        total += cost;
        while (total > maxCost) {
            const dropped = Math.abs(s.charCodeAt(left) - t.charCodeAt(left));
            left++;
            total -= dropped;
        }
        const length = right - left + 1;
        best = Math.max(best, length);
    }
    return best;
}
