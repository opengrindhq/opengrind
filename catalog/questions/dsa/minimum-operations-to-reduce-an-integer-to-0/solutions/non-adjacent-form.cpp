class Solution {
public:
    int minOperations(int n) {
        int ops = 0;
        while (n > 0) {
            if (n % 2 == 0) {
                n /= 2;
            } else {
                // Pick the move that leaves a multiple of 4, so the next bit is 0 and no move is wasted.
                n -= 2 - n % 4;
                ops++;
            }
        }
        return ops;
    }
};
