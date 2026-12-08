function getMaxRepetitions(s1, n1, s2, n2) {
    const len2 = s2.length;
    const nextPos = new Array(len2).fill(0);
    const completed = new Array(len2).fill(0);
    for (let start = 0; start < len2; start++) {
        let pos = start;
        let count = 0;
        for (const ch of s1) {
            if (ch === s2[pos]) {
                pos++;
                if (pos === len2) {
                    pos = 0;
                    count++;
                }
            }
        }
        nextPos[start] = pos;
        completed[start] = count;
    }
    let total = 0;
    let pos = 0;
    for (let i = 0; i < n1; i++) {
        total += completed[pos];
        pos = nextPos[pos];
    }
    return Math.floor(total / n2);
}
