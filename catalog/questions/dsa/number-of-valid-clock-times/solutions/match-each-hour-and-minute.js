/**
 * @param {string} time
 * @return {number}
 */
function countTime(time) {
    const hours = countMatches(time.slice(0, 2), 24);
    const minutes = countMatches(time.slice(3, 5), 60);
    const answer = hours * minutes;
    return answer;
}

function countMatches(pattern, limit) {
    let total = 0;
    for (let value = 0; value < limit; value++) {
        const tens = Math.floor(value / 10);
        const ones = value % 10;
        const tensFit = pattern[0] === "?" || pattern[0] === String(tens);
        const onesFit = pattern[1] === "?" || pattern[1] === String(ones);
        if (tensFit && onesFit) {
            total++;
        }
    }
    return total;
}
