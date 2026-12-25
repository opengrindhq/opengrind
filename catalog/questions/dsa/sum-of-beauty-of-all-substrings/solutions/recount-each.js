/**
 * @param {string} s
 * @return {number}
 */
function beautySum(s) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            const counts = new Map();
            for (let i = start; i <= end; i++) {
                counts.set(s[i], (counts.get(s[i]) || 0) + 1);
            }
            let most = 0, least = Infinity;
            for (const count of counts.values()) {
                most = Math.max(most, count);
                least = Math.min(least, count);
            }
            const beauty = most - least;
            total += beauty;
        }
    }
    return total;
}
