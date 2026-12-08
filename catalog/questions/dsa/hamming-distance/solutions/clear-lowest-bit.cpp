class Solution {
public:
    int hammingDistance(int x, int y) {
        // The differing positions are the set bits of x ^ y. Clearing the lowest set bit each time counts them.
        int diff = x ^ y;
        int count = 0;
        while (diff != 0) {
            diff &= diff - 1;
            count++;
        }
        return count;
    }
};
