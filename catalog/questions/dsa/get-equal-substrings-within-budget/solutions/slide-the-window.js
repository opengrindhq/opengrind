function equalSubstring(s, t, maxCost) {
    let left = 0;
    let total = 0;
    let best = 0;
    for (let right = 0; right < s.length; right++) {
        total += Math.abs(s.charCodeAt(right) - t.charCodeAt(right));
        while (total > maxCost) {
            total -= Math.abs(s.charCodeAt(left) - t.charCodeAt(left));
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
