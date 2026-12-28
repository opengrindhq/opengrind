function halveArray(nums) {
    const values = nums.slice();
    let total = 0;
    for (const x of nums) total += x;
    const goal = total / 2;
    let removed = 0;
    let ops = 0;
    while (removed < goal) {
        let i = 0;
        for (let j = 1; j < values.length; j++) {
            if (values[j] > values[i]) i = j;  // the biggest number now, the first one on a tie
        }
        const biggest = values[i];
        const half = biggest / 2;  // one half leaves the sum, the other stays
        values[i] = half;
        removed += half;
        ops++;
    }
    return ops;
}
