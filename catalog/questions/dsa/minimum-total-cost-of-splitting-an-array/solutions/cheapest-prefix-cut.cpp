#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<int>& nums, int k) {
        int n = (int)nums.size();
        vector<long long> best(n + 1, 1LL << 62);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            vector<int> counts(n, 0);
            long long repeated = 0;
            for (int end = start; end < n; end++) {
                int v = nums[end];
                counts[v]++;
                if (counts[v] == 2) {
                    repeated += 2;
                } else if (counts[v] > 2) {
                    repeated += 1;
                }
                long long cost = best[start] + k + repeated;
                long long soFar = best[end + 1];
                if (cost < soFar) best[end + 1] = cost;
            }
        }
        return (int)best[n];
    }
};
