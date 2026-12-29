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
        long long best = 0;
        for (int c = 0; c <= n; c++) {
            int rest = n - c;  // the smallest gardens stay incomplete
            long long costComplete = 0;
            for (int i = rest; i < n; i++) costComplete += max(0, target - sorted[i]);
            if (costComplete > newFlowers) break;
            if (c == n) {
                long long score = (long long)n * full;
                best = max(best, score);
                break;
            }
            long long budget = newFlowers - costComplete;
            int level = sorted[0];
            while (level + 1 < target) {
                // Add up what lifting every garden below level + 1 costs.
                long long cost = 0;
                for (int i = 0; i < rest; i++) cost += max(0, level + 1 - sorted[i]);
                if (cost > budget) break;
                level++;
            }
            long long score = (long long)c * full + (long long)level * partial;
            best = max(best, score);
        }
        return best;
    }
};
