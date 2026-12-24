/**
 * @param {number} n
 * @return {string}
 */
function countAndSay(n) {
    if (n === 1) return "1";
    const before = countAndSay(n - 1);
    let nextTerm = "";
    let end = 0;
    while (end < before.length) {
        // The next run starts where the last one stopped.
        const start = end;
        const digit = before[start];
        while (end < before.length && before[end] === digit) end++;
        const length = end - start;
        nextTerm += length + digit;
    }
    return nextTerm;
}
