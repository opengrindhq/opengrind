function countLongestIncreasing(nums) {
    const values = [...new Set(nums)].sort((a, b) => a - b);
    const rank = new Map(values.map((v, i) => [v, i + 1]));
    const m = values.length;
    // Block i covers the last (i & -i) of the ranks 1..i. It keeps the longest length there, and its ways.
    const bestLen = new Array(m + 1).fill(0);
    const bestCnt = new Array(m + 1).fill(0);

    // The longest length over ranks 1..i, and its ways.
    const query = (i) => {
        let length = 0;
        let count = 0;
        for (; i > 0; i -= i & -i) {
            if (bestLen[i] > length) {
                length = bestLen[i];
                count = bestCnt[i];
            } else if (bestLen[i] === length) {
                count += bestCnt[i];
            }
        }
        return [length, count];
    };

    // Tell every block that covers rank i.
    const update = (i, length, count) => {
        for (; i <= m; i += i & -i) {
            if (length > bestLen[i]) {
                bestLen[i] = length;
                bestCnt[i] = count;
            } else if (length === bestLen[i]) {
                bestCnt[i] += count;
            }
        }
    };

    for (const x of nums) {
        const r = rank.get(x);
        const [prevLen, prevCnt] = query(r - 1); // smaller values only
        const newLen = prevLen === 0 ? 1 : prevLen + 1;
        const newCnt = prevLen === 0 ? 1 : prevCnt;
        update(r, newLen, newCnt);
    }
    return query(m)[1];
}
