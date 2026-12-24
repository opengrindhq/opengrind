/**
 * @param {number} n
 * @return {string}
 */
function countAndSay(n) {
    let term = "1";
    for (let number = 2; number <= n; number++) {
        const before = term;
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
        term = nextTerm;
    }
    return term;
}
