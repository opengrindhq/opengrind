#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<int>& nums, int k, int m) {
        int n = nums.size();
        const long long NEG = -(1LL << 60);
        vector<long long> pre(n + 1, 0);
        for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
        // Row i holds the best total of each count inside the first i elements. Only the last m + 1 rows are kept.
        int w = m + 1;
        vector<vector<long long>> rows(w, vector<long long>(k + 1, NEG));
        rows[0][0] = 0;
        // best[j]: what the best start so far is worth to the j-th subarray.
        vector<long long> best(k + 1, NEG);
        for (int i = 1; i <= n; i++) {
            int s = i - m;
            vector<long long> row = rows[(i - 1) % w];
            for (int j = 1; j <= min(k, i / m); j++) {
                // Starting right after the first s elements has just become long enough.
                long long before = rows[s % w][j - 1];
                long long worth = before - pre[s];
                best[j] = max(best[j], worth);
                long long take = pre[i] + best[j];
                long long skip = row[j];
                row[j] = max(skip, take);
            }
            rows[i % w] = row;
        }
        return (int)rows[n % w][k];
    }
};
