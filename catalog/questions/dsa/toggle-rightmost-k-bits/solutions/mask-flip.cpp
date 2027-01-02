class Solution {
public:
    int toggleRightmostBits(int n, int k) {
        long long mask = (1LL << k) - 1; // a 1 in each of the rightmost k positions
        return (int)(n ^ mask); // a 1 in mask toggles the bit of n, a 0 keeps it
    }
};
