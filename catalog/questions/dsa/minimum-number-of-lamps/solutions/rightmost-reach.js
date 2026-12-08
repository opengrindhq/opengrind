/**
 * @param {string} s
 * @return {number}
 */
function minLamps(s) {
    const n = s.length;
    const lit = new Array(n).fill(false);
    for (let i = 0; i < n; i++) {
        if (s[i] === '*') {
            for (let j = i - 1; j <= i + 1; j++)
                if (j >= 0 && j < n) lit[j] = true;
        }
    }
    let count = 0;
    for (let i = 0; i < n; i++) {
        if (lit[i]) continue;
        count++;
        const spot = (i + 1 < n && s[i + 1] === '.') ? i + 1 : i;
        for (let j = spot - 1; j <= spot + 1; j++)
            if (j >= 0 && j < n) lit[j] = true;
    }
    return count;
}
