/**
 * @param {string} s
 * @return {number}
 */
function maxDifferingPositions(s) {
    const n = s.length;
    const t = [...s].sort();
    let best = 0;
    while (true) {
        let changed = 0;
        for (let k = 0; k < n; k++) {
            if (t[k] !== s[k]) {
                changed++;
            }
        }
        best = Math.max(best, changed);

        // Step to the next order, the way a dictionary lists them.
        let i = n - 2;
        while (i >= 0 && t[i] >= t[i + 1]) {
            i--;
        }
        if (i < 0) {
            return best;
        }
        let j = n - 1;
        while (t[j] <= t[i]) {
            j--;
        }
        [t[i], t[j]] = [t[j], t[i]];
        for (let left = i + 1, right = n - 1; left < right; left++, right--) {
            [t[left], t[right]] = [t[right], t[left]];
        }
    }
}
