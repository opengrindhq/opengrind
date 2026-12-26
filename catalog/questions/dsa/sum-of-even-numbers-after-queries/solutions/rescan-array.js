function sumEvenAfterQueries(nums, queries) {
    const result = [];
    for (const [val, idx] of queries) {
        nums[idx] += val;
        let total = 0;
        for (const x of nums) {
            if (x % 2 === 0) {
                total += x;
            }
        }
        result.push(total);
    }
    return result;
}
