class Solution {
public:
    int candiesLeft(int n, int k) {
        int left = n;
        int taken = 0;
        while (taken < k) {
            if (left < 1) return -1;
            left -= 1;
            taken += 1;
        }
        return left;
    }
};
