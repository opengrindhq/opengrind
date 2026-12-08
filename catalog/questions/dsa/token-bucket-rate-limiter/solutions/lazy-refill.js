/**
 * @param {number} capacity
 * @param {number} refillPerSecond
 * @param {number[]} timestamps
 * @return {boolean[]}
 */
function allowRequests(capacity, refillPerSecond, timestamps) {
    // Tokens are counted in thousandths, so partial refills stay exact whole numbers.
    const limit = capacity * 1000;
    let tokens = limit;
    let last = 0;
    const answers = [];
    for (const t of timestamps) {
        tokens = Math.min(limit, tokens + (t - last) * refillPerSecond);
        last = t;
        if (tokens >= 1000) {
            tokens -= 1000;
            answers.push(true);
        } else {
            answers.push(false);
        }
    }
    return answers;
}
