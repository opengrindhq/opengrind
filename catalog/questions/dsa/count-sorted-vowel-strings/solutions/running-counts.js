/**
 * @param {number} n
 * @return {number}
 */
function countVowelStrings(n) {
    const counts = [1, 1, 1, 1, 1];
    for (let step = 1; step < n; step++) {
        let total = 0;
        for (let v = 0; v < 5; v++) {
            total += counts[v];
            counts[v] = total;
        }
    }
    return counts.reduce((a, b) => a + b, 0);
}
