/**
 * @param {string[]} queries
 * @param {string[]} dictionary
 * @return {string[]}
 */
function twoEditWords(queries, dictionary) {
    const result = [];
    for (const word of queries) {
        for (const candidate of dictionary) {
            let mismatches = 0;
            for (let i = 0; i < word.length && mismatches <= 2; i++) {
                if (word[i] !== candidate[i]) mismatches++;
            }
            if (mismatches <= 2) {
                result.push(word);
                break;
            }
        }
    }
    return result;
}
