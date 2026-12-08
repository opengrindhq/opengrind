function climbStairs(n) {
    let before = 1, ways = 1;
    for (let i = 1; i < n; i++) {
        const next = before + ways;
        before = ways;
        ways = next;
    }
    return ways;
}
