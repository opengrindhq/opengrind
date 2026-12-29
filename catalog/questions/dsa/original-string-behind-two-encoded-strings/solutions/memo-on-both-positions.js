function possiblyEquals(s1, s2) {
    const n1 = s1.length, n2 = s2.length;
    const isDigit = (c) => c >= "0" && c <= "9";
    const memo = new Map();

    // A run of digits can split into several numbers, so each prefix of the run is one reading.
    const readings = (s, i) => {
        let end = i;
        while (end < s.length && isDigit(s[end])) end++;
        const out = [];
        for (let stop = i + 1; stop <= end; stop++) out.push(s.slice(i, stop));
        return out;
    };

    // gap: characters of the original that s1 has passed beyond s2 (negative when s2 is ahead).
    // Only the string that is behind moves, so the one ahead waits for it.
    const can = (i, j, gap) => {
        if (i === n1 && j === n2) return gap === 0;
        const state = `${i},${j},${gap}`;
        const known = memo.get(state);
        if (known !== undefined) return known;
        let works = false;
        if (gap > 0) {
            if (j < n2) {
                if (isDigit(s2[j])) {
                    for (const piece of readings(s2, j)) {
                        if (can(i, j + piece.length, gap - Number(piece))) { works = true; break; }
                    }
                } else {
                    works = can(i, j + 1, gap - 1);
                }
            }
        } else if (gap < 0) {
            if (i < n1) {
                if (isDigit(s1[i])) {
                    for (const piece of readings(s1, i)) {
                        if (can(i + piece.length, j, gap + Number(piece))) { works = true; break; }
                    }
                } else {
                    works = can(i + 1, j, gap + 1);
                }
            }
        } else {
            // Both strings stand at the same place in the original.
            if (i < n1 && isDigit(s1[i])) {
                for (const piece of readings(s1, i)) {
                    if (can(i + piece.length, j, Number(piece))) { works = true; break; }
                }
            }
            if (!works && j < n2 && isDigit(s2[j])) {
                for (const piece of readings(s2, j)) {
                    if (can(i, j + piece.length, -Number(piece))) { works = true; break; }
                }
            }
            if (!works && i < n1 && j < n2 && !isDigit(s1[i]) && s1[i] === s2[j]) {
                works = can(i + 1, j + 1, 0);
            }
        }
        memo.set(state, works);
        return works;
    };

    const answer = can(0, 0, 0);
    return answer;
}
