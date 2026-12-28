function allUniqueInRanges(nums, queries) {
    const n = nums.length;
    const last = new Map(); // value -> the index it was last seen at
    const prev = []; // prev[i] is the link of i: where nums[i] last appeared before i, or -1
    for (let i = 0; i < n; i++) {
        const link = last.has(nums[i]) ? last.get(nums[i]) : -1;
        prev.push(link);
        last.set(nums[i], i);
    }
    const table = [prev]; // table[k][i] is the largest link among the 2^k positions from i
    for (let size = 2; size <= n; size *= 2) {
        const half = size / 2;
        const below = table[table.length - 1];
        const row = [];
        for (let start = 0; start + size <= n; start++) {
            const first = below[start]; // the block's first half
            const second = below[start + half]; // its second half
            row.push(Math.max(first, second));
        }
        table.push(row);
    }
    const answers = [];
    for (const [l, r] of queries) {
        const length = r - l + 1;
        let k = 0;
        while (1 << (k + 1) <= length) k++;
        const span = 1 << k; // the largest power of two that fits
        const tail = r - span + 1; // the second block ends at r
        const front = table[k][l];
        const back = table[k][tail];
        const top = Math.max(front, back);
        answers.push(top < l); // every link leaves the range
    }
    return answers;
}
