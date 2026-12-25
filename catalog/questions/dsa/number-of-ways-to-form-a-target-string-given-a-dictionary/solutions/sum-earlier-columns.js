function numWays(words, target) {
    const MOD = 1000000007;
    const width = words[0].length;
    // letterCount[k][code]: how many words hold that letter in column k.
    const letterCount = Array.from({ length: width }, () => new Array(26).fill(0));
    for (const word of words) {
        for (let k = 0; k < width; k++) letterCount[k][word.charCodeAt(k) - 97]++;
    }
    // ends[k]: how many ways there are to spell the letters so far, with the latest one taken from column k.
    const first = target.charCodeAt(0) - 97;
    let ends = letterCount.map((counts) => counts[first]);
    for (let i = 1; i < target.length; i++) {
        const code = target.charCodeAt(i) - 97;
        const newEnds = [];
        for (let k = 0; k < width; k++) {
            // A column can only follow the columns before it, so add up all of those again for each column.
            let total = 0;
            for (let j = 0; j < k; j++) total += ends[j];
            const count = letterCount[k][code];
            newEnds.push((total * count) % MOD);
        }
        ends = newEnds;
    }
    const answer = ends.reduce((sum, ways) => (sum + ways) % MOD, 0);
    return answer;
}
