function countAsterisks(s) {
    let count = 0;
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        if (ch === "*") {
            let bars = 0;
            for (let j = 0; j < i; j++) {
                if (s[j] === "|") {
                    bars++;
                }
            }
            // An even number of bars means every pair that opened has closed.
            if (bars % 2 === 0) {
                count++;
            }
        }
    }
    return count;
}
