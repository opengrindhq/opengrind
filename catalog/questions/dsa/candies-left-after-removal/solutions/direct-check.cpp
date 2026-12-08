class Solution {
public:
    int candiesLeft(int n, int k) {
        if (k > n) return -1;
        return n - k;
    }
};
