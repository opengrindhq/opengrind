function countLongestIncreasing(nums) {
    const values = [...new Set(nums)].sort((a, b) => a - b);
    const rankOf = new Map(values.map((v, i) => [v, i + 1]));
    const m = values.length;
    const bestLen = new Array(m + 1).fill(0);
    const bestCount = new Array(m + 1).fill(0);

    const query = (i) => {
        let len = 0;
        let cnt = 0;
        for (; i > 0; i -= i & -i) {
            if (bestLen[i] > len) {
                len = bestLen[i];
                cnt = bestCount[i];
            } else if (bestLen[i] === len) {
                cnt += bestCount[i];
            }
        }
        return [len, cnt];
    };

    for (const x of nums) {
        const rank = rankOf.get(x);
        const [prevLen, prevCnt] = query(rank - 1);
        const newLen = prevLen === 0 ? 1 : prevLen + 1;
        const newCnt = prevLen === 0 ? 1 : prevCnt;
        for (let i = rank; i <= m; i += i & -i) {
            if (newLen > bestLen[i]) {
                bestLen[i] = newLen;
                bestCount[i] = newCnt;
            } else if (newLen === bestLen[i]) {
                bestCount[i] += newCnt;
            }
        }
    }
    return query(m)[1];
}
