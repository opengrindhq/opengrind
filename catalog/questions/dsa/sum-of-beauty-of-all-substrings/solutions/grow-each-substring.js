/**
 * @param {string} s
 * @return {number}
 */
function beautySum(s) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        const counts = new Array(26).fill(0);
        for (let end = start; end < n; end++) {
            const letter = s[end];
            counts[letter.charCodeAt(0) - 97]++;
            let most = 0, least = Infinity;
            for (const c of counts) {
                if (c > 0) {
                    most = Math.max(most, c);
                    least = Math.min(least, c);
                }
            }
            const beauty = most - least;
            total += beauty;
        }
    }
    return total;
}
