class Solution {
public:
    int toggleRightmostBits(int n, int k) {
        long long mask = (1LL << k) - 1;
        return (int)(n ^ mask);
    }
};
