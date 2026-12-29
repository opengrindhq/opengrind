class Solution {
public:
    int countHousePlacements(int n) {
        const long long MOD = 1000000007LL;
        // The counts for one side with 0 plots and with 1 plot: no plots is one pattern, one plot is empty or a house.
        long long prev = 1, cur = 2;
        for (int plots = 2; plots <= n; plots++) {
            long long total = (cur + prev) % MOD;  // the new plot is empty, or has a house
            prev = cur;
            cur = total;
        }
        return (int)(cur * cur % MOD);
    }
};
