/**
 * @param {string} s
 * @return {number}
 */
function minRotations(s) {
    const n = s.length;
    // border[i] is the length of the longest border of the first i + 1 letters.
    const border = new Array(n).fill(0);
    let same = 0;
    for (let i = 1; i < n; i++) {
        while (same > 0 && s[i] !== s[same]) same = border[same - 1];
        if (s[i] === s[same]) same++;
        border[i] = same;
    }
    const turns = n - border[n - 1];
    return n % turns === 0 ? turns : n;
}
