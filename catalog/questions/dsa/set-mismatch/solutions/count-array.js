function findErrorNums(nums) {
    const n = nums.length;
    const seen = new Array(n + 1).fill(0);
    for (const x of nums) {
        seen[x]++;
    }
    let dup = 0, missing = 0;
    for (let v = 1; v <= n; v++) {
        if (seen[v] === 2) {
            dup = v;
        } else if (seen[v] === 0) {
            missing = v;
        }
    }
    return [dup, missing];
}
