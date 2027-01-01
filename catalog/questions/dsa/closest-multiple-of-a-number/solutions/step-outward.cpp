class Solution {
public:
    int closestMultiple(int n, int m) {
        for (int gap = 0; gap < m; gap++) {
            // The lower number goes first, so it wins a tie.
            int lower = n - gap;
            int lowerOver = lower % m;
            if (lowerOver == 0) return lower;
            int upper = n + gap;
            int upperOver = upper % m;
            if (upperOver == 0) return upper;
        }
        return n;  // never reached: a multiple is at most m / 2 away
    }
};
