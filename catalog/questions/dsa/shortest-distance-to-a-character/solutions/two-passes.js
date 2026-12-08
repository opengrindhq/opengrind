/**
 * @param {string} s
 * @param {string} c
 * @return {number[]}
 */
function shortestToChar(s, c) {
    const n = s.length;
    const answer = new Array(n).fill(n);
    let last = -1;
    for (let i = 0; i < n; i++) {
        if (s[i] === c) last = i;
        if (last >= 0) answer[i] = i - last;
    }
    last = -1;
    for (let i = n - 1; i >= 0; i--) {
        if (s[i] === c) last = i;
        if (last >= 0) answer[i] = Math.min(answer[i], last - i);
    }
    return answer;
}
