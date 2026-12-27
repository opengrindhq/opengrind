/**
 * @param {number} capacity
 * @param {number} refillPerSecond
 * @param {number[]} timestamps
 * @return {boolean[]}
 */
function allowRequests(capacity, refillPerSecond, timestamps) {
    // Tokens are counted in thousandths, so partial refills stay exact whole numbers.
    const limit = capacity * 1000;
    let last = 0;
    let tokens = limit;
    const answers = [];
    for (const t of timestamps) {
        const gap = t - last;
        last = t;
        const earned = gap * refillPerSecond;
        const level = Math.min(limit, tokens + earned);
        tokens = level;
        if (level >= 1000) {
            tokens -= 1000;
            answers.push(true);
        } else {
            answers.push(false);
        }
    }
    return answers;
}
