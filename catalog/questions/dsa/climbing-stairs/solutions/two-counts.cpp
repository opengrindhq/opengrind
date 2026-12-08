class Solution {
public:
    int climbStairs(int n) {
        int before = 1, ways = 1;
        for (int i = 1; i < n; i++) {
            int next = before + ways;
            before = ways;
            ways = next;
        }
        return ways;
    }
};
