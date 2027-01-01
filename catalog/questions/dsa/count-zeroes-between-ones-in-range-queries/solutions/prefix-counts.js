function countZerosBetweenOnes(nums, queries) {
    const n = nums.length;
    // prefix[i] is how many 1s sit before index i.
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
    // nextOne[i] is the nearest 1 at or after index i, or n if there is none.
    const nextOne = new Array(n + 1).fill(n);
    for (let i = n - 1; i >= 0; i--) nextOne[i] = nums[i] === 1 ? i : nextOne[i + 1];
    // prevOne[i] is the nearest 1 at or before index i, or -1 if there is none.
    const prevOne = new Array(n).fill(-1);
    let last = -1;
    for (let i = 0; i < n; i++) {
        if (nums[i] === 1) last = i;
        prevOne[i] = last;
    }
    const result = [];
    for (const [l, r] of queries) {
        const first = nextOne[l];
        if (first > r) {
            result.push(0);
            continue;
        }
        const lastOne = prevOne[r];
        const upToLast = prefix[lastOne + 1];
        const beforeFirst = prefix[first];
        const ones = upToLast - beforeFirst;
        const span = lastOne - first + 1;
        result.push(span - ones);
    }
    return result;
}
