class Solution {
public:
    int hammingDistance(int x, int y) {
        // x ^ y has a 1 exactly where the two numbers differ. Each pass clears its lowest 1, so the passes count them.
        int diff = x ^ y;
        int remaining = diff;
        int count = 0;
        while (remaining != 0) {
            count++;
            int below = remaining - 1;
            int rest = remaining & below;
            remaining = rest;
        }
        return count;
    }
};
