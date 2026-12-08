function singleNumber(nums) {
    let total = 0;
    for (const x of nums) total ^= x;
    const low = total & -total;
    let first = 0;
    for (const x of nums) {
        if ((x & low) !== 0) first ^= x;
    }
    return [first, total ^ first];
}
