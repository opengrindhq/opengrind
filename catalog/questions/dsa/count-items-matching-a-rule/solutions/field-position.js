/**
 * @param {string[][]} items
 * @param {string} ruleKey
 * @param {string} ruleValue
 * @return {number}
 */
function countMatches(items, ruleKey, ruleValue) {
    const field = { type: 0, color: 1, name: 2 }[ruleKey];
    let count = 0;
    for (const item of items) {
        if (item[field] === ruleValue) {
            count++;
        }
    }
    return count;
}
