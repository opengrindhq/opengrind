/**
 * @param {string[]} queries
 * @param {string} pattern
 * @return {boolean[]}
 */
function camelMatch(queries, pattern) {
    const answer = [];
    for (const query of queries) {
        // j: how many pattern letters are found, so pattern[j] is the letter needed next.
        let j = 0;
        let ok = true;
        for (const ch of query) {
            if (j < pattern.length && ch === pattern[j]) {
                j++;
            } else if (ch >= "A" && ch <= "Z") {
                // A capital letter the pattern cannot supply at this point rules the query out.
                ok = false;
                break;
            }
        }
        answer.push(ok && j === pattern.length);
    }
    return answer;
}
