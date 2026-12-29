class Solution {
public:
    int minOperations(int n) {
        int ops = 0;
        while (n > 0) {
            if (n % 2 == 0) {
                n /= 2;
            } else {
                // Pick the move that leaves a multiple of 4, so the next bit is 0 and no move is wasted.
                int down = n - 1, up = n + 1;
                n = down % 4 == 0 ? down : up;
                ops++;
            }
        }
        return ops;
    }
};
