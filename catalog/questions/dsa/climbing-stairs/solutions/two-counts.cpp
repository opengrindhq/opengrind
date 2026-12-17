class Solution {
public:
    int climbStairs(int n) {
        int before = 1, ways = 1;  // routes to the ground, and to the first step
        for (int step = 2; step <= n; step++) {
            int total = ways + before;  // a single step from one below, or a double step from two below
            before = ways;
            ways = total;
        }
        return ways;
    }
};
