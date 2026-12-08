/**
 * @param {number[]} hours
 * @return {number}
 */
function countCompleteDayPairs(hours) {
    const count = new Array(24).fill(0);  // how many earlier hours had each remainder when divided by 24
    let pairs = 0;
    for (const h of hours) {
        const r = h % 24;
        pairs += count[(24 - r) % 24];
        count[r]++;
    }
    return pairs;
}
