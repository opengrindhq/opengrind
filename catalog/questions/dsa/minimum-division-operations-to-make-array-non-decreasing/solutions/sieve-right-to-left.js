function minOperations(nums) {
    let top = 1;
    for (const x of nums) top = Math.max(top, x);
    // spf[v] is the smallest prime factor of v; primes and 1 map to themselves.
    const spf = new Array(top + 1);
    for (let v = 0; v <= top; v++) spf[v] = v;
    let root = 1;
    while ((root + 1) * (root + 1) <= top) root++;
    // Largest p first, so the smallest factor is written last and stays.
    for (let p = root; p >= 2; p--) {
        const square = p * p;
        for (let j = square; j <= top; j += p) spf[j] = p;
    }
    let ops = 0, limit = top;
    for (let i = nums.length - 1; i >= 0; i--) {
        const x = nums[i];
        const small = spf[x];
        if (x <= limit) {
            limit = x;
        } else if (small <= limit) {
            ops++;
            limit = small;
        } else {
            return -1;
        }
    }
    return ops;
}
