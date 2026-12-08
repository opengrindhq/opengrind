class Solution {
public:
    long long minSensors(int n, int m, int k) {
        long long side = 2LL * k + 1;
        long long across = (n + side - 1) / side;
        long long down = (m + side - 1) / side;
        return across * down;
    }
};
