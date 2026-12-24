function minExtraChar(s, dictionary) {
    const words = new Set(dictionary);
    const n = s.length;
    const fewest = [0];  // fewest[i]: the fewest extra letters in the first i letters of s
    for (let i = 1; i <= n; i++) {
        const leave = fewest[i - 1] + 1;  // leave the last letter over
        fewest.push(leave);
        for (let start = 0; start < i; start++) {
            const piece = s.slice(start, i);  // or end with a word
            if (words.has(piece)) {
                const take = fewest[start];
                fewest[i] = Math.min(fewest[i], take);
            }
        }
    }
    return fewest[n];
}
