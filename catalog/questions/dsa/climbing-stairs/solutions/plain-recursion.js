function climbStairs(n) {
    if (n <= 1) return 1;  // the ground: stay put. The first step: one single step.
    let ways = 0;
    for (const move of [1, 2]) {  // the last move: a single step or a double step
        const below = n - move;
        const routes = climbStairs(below);
        const total = ways + routes;
        ways = total;
    }
    return ways;
}
