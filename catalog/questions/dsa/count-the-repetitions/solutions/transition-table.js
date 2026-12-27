function getMaxRepetitions(s1, n1, s2, n2) {
    const len2 = s2.length;
    // A place is the index in s2 of the letter needed next. For each place a copy of s1 can start at:
    // the place it ends at, and how many whole s2 it finishes.
    const nextPos = new Array(len2).fill(0);
    const completed = new Array(len2).fill(0);
    for (let start = 0; start < len2; start++) {
        let pos = start;
        let count = 0;
        for (const ch of s1) {
            const needed = s2[pos];
            if (ch === needed) {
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
    let place = 0;
    for (let copy = 1; copy <= n1; copy++) {
        const gained = completed[place];
        total += gained;
        place = nextPos[place];
    }
    return Math.floor(total / n2);
}
