/**
 * @param {string} text
 * @return {number[]}
 */
function zFunction(text) {
    const n = text.length;
    const z = new Array(n).fill(0);
    let left = 0, right = 0;
    for (let i = 1; i < n; i++) {
        if (i < right) z[i] = Math.min(right - i, z[i - left]);
        while (i + z[i] < n && text[z[i]] === text[i + z[i]]) z[i]++;
        if (i + z[i] > right) {
            left = i;
            right = i + z[i];
        }
    }
    return z;
}

/**
 * @param {string} s
 * @param {string} pattern
 * @return {number}
 */
function minStartingIndex(s, pattern) {
    const n = s.length, m = pattern.length;
    const reversedS = s.split("").reverse().join("");
    const reversedPattern = pattern.split("").reverse().join("");
    const fromLeft = zFunction(pattern + "#" + s);
    const fromRight = zFunction(reversedPattern + "#" + reversedS);
    for (let i = 0; i + m <= n; i++) {
        const matched = fromLeft[m + 1 + i];
        if (matched >= m) return i;
        const end = i + m - 1;
        if (fromRight[m + 1 + (n - 1 - end)] >= m - matched - 1) return i;
    }
    return -1;
}
