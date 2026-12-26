function countAdjacentPairs(strings) {
    return strings.map(s => {
        let count = 0;
        for (let i = 0; i + 1 < s.length; i++) {
            let repeat = false;
            for (let j = 0; j < i; j++) {
                if (s[j] === s[i] && s[j + 1] === s[i + 1]) {
                    repeat = true;
                    break;
                }
            }
            if (!repeat) {
                count++;
            }
        }
        return count;
    });
}
