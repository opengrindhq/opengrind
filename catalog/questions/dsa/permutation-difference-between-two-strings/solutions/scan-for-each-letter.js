function findPermutationDifference(s, t) {
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        for (let j = 0; j < t.length; j++) {
            if (t[j] === ch) {
                const gap = Math.abs(i - j);
                total += gap;
                break;
            }
        }
    }
    return total;
}
