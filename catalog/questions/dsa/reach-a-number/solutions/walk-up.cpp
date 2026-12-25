class Solution {
public:
    int reachNumber(int target) {
        long long goal = target < 0 ? -(long long)target : (long long)target;
        long long total = 0;
        int moves = 0;
        long long gap = -goal;
        while (gap < 0 || gap % 2 != 0) {
            moves++;
            total += moves;
            gap = total - goal;
        }
        return moves;
    }
};
