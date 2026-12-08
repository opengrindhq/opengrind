function sumEvenAfterQueries(nums, queries) {
    let evenSum = 0;
    for (const x of nums) {
        if (x % 2 === 0) {
            evenSum += x;
        }
    }

    const result = [];
    for (let i = 0; i < queries.length; i++) {
        const val = queries[i][0];
        const idx = queries[i][1];
        const oldVal = nums[idx];

        if (oldVal % 2 === 0) {
            evenSum -= oldVal;
        }

        const newVal = oldVal + val;
        nums[idx] = newVal;

        if (newVal % 2 === 0) {
            evenSum += newVal;
        }

        result.push(evenSum);
    }

    return result;
}
