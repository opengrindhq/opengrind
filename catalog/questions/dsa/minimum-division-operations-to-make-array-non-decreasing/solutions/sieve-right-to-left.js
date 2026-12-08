function minOperations(nums) {
    let top = 1;
    for (const x of nums) top = Math.max(top, x);
    // spf[x] is the smallest prime factor of x; primes and 1 map to themselves.
    const spf = new Array(top + 1);
    for (let x = 0; x <= top; x++) spf[x] = x;
    let root = 1;
    while ((root + 1) * (root + 1) <= top) root++;
    for (let p = root; p >= 2; p--) {
        for (let j = p * p; j <= top; j += p) spf[j] = p;
    }
    let ops = 0, nxt = top;
    for (let i = nums.length - 1; i >= 0; i--) {
        const x = nums[i];
        if (x <= nxt) {
            nxt = x;
        } else if (spf[x] <= nxt) {
            ops++;
            nxt = spf[x];
        } else {
            return -1;
        }
    }
    return ops;
}
