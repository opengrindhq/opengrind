/**
 * @param {string[]} queries
 * @param {string} pattern
 * @return {boolean[]}
 */
function camelMatch(queries, pattern) {
    const matches = (query) => {
        let j = 0;
        for (const ch of query) {
            if (j < pattern.length && ch === pattern[j]) {
                j++;
            } else if (ch >= "A" && ch <= "Z") {
                // A capital letter the pattern cannot supply at this point rules the query out.
                return false;
            }
        }
        return j === pattern.length;
    };
    return queries.map(matches);
}
