#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumBeauty(vector<int>& flowers, long long newFlowers, int target, int full, int partial) {
        vector<int> sorted = flowers;
        sort(sorted.begin(), sorted.end());
        int n = sorted.size();
        if (sorted[0] >= target) return (long long)n * full;
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + sorted[i];
        long long best = 0, costComplete = 0;
        for (int c = 0; c <= n; c++) {
            if (c > 0) costComplete += max(0LL, (long long)target - sorted[n - c]);
            if (costComplete > newFlowers) break;
            if (c == n) {
                long long score = (long long)n * full;
                best = max(best, score);
                break;
            }
            long long budget = newFlowers - costComplete;
            int rest = n - c;
            long long low = sorted[0], high = target - 1;
            while (low < high) {
                long long mid = (low + high + 1) / 2;
                int below = lower_bound(sorted.begin(), sorted.end(), (int)mid) - sorted.begin();
                int cnt = min(rest, below);
                long long cost = mid * cnt - prefix[cnt];
                if (cost <= budget) {
                    low = mid;
                } else {
                    high = mid - 1;
                }
            }
            long long score = (long long)c * full + low * partial;
            best = max(best, score);
        }
        return best;
    }
};
