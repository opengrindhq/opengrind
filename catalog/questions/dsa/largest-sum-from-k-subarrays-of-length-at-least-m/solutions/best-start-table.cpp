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
        int w = m + 1;
        vector<vector<long long>> rows(w, vector<long long>(k + 1, NEG));
        rows[0][0] = 0;
        vector<long long> best(k + 1, NEG);
        for (int i = 1; i <= n; i++) {
            int s = i - m;
            if (s >= 0) {
                for (int j = 1; j <= min(k, s / m + 1); j++)
                    best[j] = max(best[j], rows[s % w][j - 1] - pre[s]);
            }
            vector<long long> row = rows[(i - 1) % w];
            for (int j = 1; j <= min(k, i / m); j++)
                row[j] = max(row[j], pre[i] + best[j]);
            rows[i % w] = row;
        }
        return (int)rows[n % w][k];
    }
};
