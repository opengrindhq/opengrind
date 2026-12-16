function climbStairs(n) {
    let before = 1, ways = 1;  // routes to the ground, and to the first step
    for (let step = 2; step <= n; step++) {
        const total = ways + before;  // a single step from one below, or a double step from two below
        before = ways;
        ways = total;
    }
    return ways;
}
