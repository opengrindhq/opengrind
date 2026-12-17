class Solution {
public:
    int climbStairs(int n) {
        if (n <= 1) return 1;  // the ground: stay put. The first step: one single step.
        int ways = 0;
        for (int move = 1; move <= 2; move++) {  // the last move: a single step or a double step
            int below = n - move;
            int routes = climbStairs(below);
            int total = ways + routes;
            ways = total;
        }
        return ways;
    }
};
