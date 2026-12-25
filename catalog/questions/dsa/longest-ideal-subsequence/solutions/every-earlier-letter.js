/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function longestIdealString(s, k) {
    const n = s.length;
    // best[i] is the longest ideal string that ends at position i. Alone, a letter is a string of 1.
    const best = new Array(n).fill(1);
    let answer = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < i; j++) {
            if (Math.abs(s.charCodeAt(i) - s.charCodeAt(j)) <= k) best[i] = Math.max(best[i], best[j] + 1);
        }
        answer = Math.max(answer, best[i]);
    }
    return answer;
}
