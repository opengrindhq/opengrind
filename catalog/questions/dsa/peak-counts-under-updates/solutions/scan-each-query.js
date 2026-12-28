function countOfPeaks(nums, queries) {
    const values = nums.slice();
    const answer = [];
    for (const [kind, a, b] of queries) {
        if (kind === 1) {
            let count = 0;
            // Only indices strictly inside the range have both neighbours in it.
            for (let i = a + 1; i < b; i++) {
                const before = values[i - 1], here = values[i], after = values[i + 1];
                const found = before < here && here > after ? 1 : 0;
                count += found;
            }
            answer.push(count);
        } else {
            values[a] = b;
        }
    }
    return answer;
}
