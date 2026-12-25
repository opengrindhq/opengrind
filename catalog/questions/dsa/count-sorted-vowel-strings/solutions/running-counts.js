/**
 * @param {number} n
 * @return {number}
 */
function countVowelStrings(n) {
    const counts = [1, 1, 1, 1, 1];
    for (let length = 2; length <= n; length++) {
        let total = 0;
        for (let v = 0; v < 5; v++) {
            const same = counts[v];  // read before it is written over
            total += same;
            counts[v] = total;
        }
    }
    const answer = counts.reduce((a, b) => a + b, 0);
    return answer;
}
