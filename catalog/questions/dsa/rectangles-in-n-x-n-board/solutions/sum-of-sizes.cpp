class Solution {
public:
    int countNonSquareRectangles(int n) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (int h = 1; h <= n; h++) {
            for (int w = 1; w <= n; w++) {
                if (h != w) {
                    long long down = n - h + 1;
                    long long across = n - w + 1;
                    long long places = down * across;
                    total += places;
                }
            }
        }
        return (int)(total % MOD);
    }
};
