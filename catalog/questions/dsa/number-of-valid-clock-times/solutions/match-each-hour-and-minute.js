/**
 * @param {string} time
 * @return {number}
 */
function countTime(time) {
    const countMatches = (pattern, limit) => {
        let total = 0;
        for (let value = 0; value < limit; value++) {
            const digits = String(value).padStart(2, "0");
            if ([0, 1].every(i => pattern[i] === "?" || pattern[i] === digits[i])) {
                total++;
            }
        }
        return total;
    };
    return countMatches(time.slice(0, 2), 24) * countMatches(time.slice(3, 5), 60);
}
