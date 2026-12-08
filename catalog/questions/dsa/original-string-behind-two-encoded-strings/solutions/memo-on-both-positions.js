function possiblyEquals(s1, s2) {
    const n1 = s1.length, n2 = s2.length;
    const isDigit = (c) => c >= "0" && c <= "9";
    const memo = new Map();

    // Each prefix of a run of digits is one number: [characters used, value].
    const readings = (s, i) => {
        let end = i;
        while (end < s.length && isDigit(s[end])) end++;
        const out = [];
        for (let t = 1; t <= end - i; t++) out.push([t, Number(s.slice(i, i + t))]);
        return out;
    };

    // gap: characters of the original that s1 has passed beyond s2 (negative when s2 is ahead).
    const can = (i, j, gap) => {
        if (i === n1 && j === n2) return gap === 0;
        const key = `${i},${j},${gap}`;
        if (memo.has(key)) return memo.get(key);
        let result = false;
        if (gap > 0) {
            if (j < n2) {
                if (isDigit(s2[j])) {
                    result = readings(s2, j).some(([t, k]) => can(i, j + t, gap - k));
                } else {
                    result = can(i, j + 1, gap - 1);
                }
            }
        } else if (gap < 0) {
            if (i < n1) {
                if (isDigit(s1[i])) {
                    result = readings(s1, i).some(([t, k]) => can(i + t, j, gap + k));
                } else {
                    result = can(i + 1, j, gap + 1);
                }
            }
        } else {
            if (i < n1 && isDigit(s1[i])) {
                result = readings(s1, i).some(([t, k]) => can(i + t, j, k));
            }
            if (!result && j < n2 && isDigit(s2[j])) {
                result = readings(s2, j).some(([t, k]) => can(i, j + t, -k));
            }
            if (!result && i < n1 && j < n2 && !isDigit(s1[i]) && s1[i] === s2[j]) {
                result = can(i + 1, j + 1, 0);
            }
        }
        memo.set(key, result);
        return result;
    };

    return can(0, 0, 0);
}
