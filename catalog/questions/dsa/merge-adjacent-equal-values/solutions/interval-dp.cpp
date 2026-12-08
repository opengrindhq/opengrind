#include <vector>
using namespace std;

class Solution {
public:
    int minFinalLength(vector<int>& values) {
        int n = values.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + values[i];
        vector<vector<bool>> can(n, vector<bool>(n, false));
        for (int i = 0; i < n; i++) can[i][i] = true;
        for (int len = 2; len <= n; len++) {
            for (int i = 0; i + len <= n; i++) {
                int j = i + len - 1;
                for (int k = i; k < j; k++) {
                    long long leftSum = prefix[k + 1] - prefix[i];
                    long long rightSum = prefix[j + 1] - prefix[k + 1];
                    if (can[i][k] && can[k + 1][j] && leftSum == rightSum) {
                        can[i][j] = true;
                        break;
                    }
                }
            }
        }
        const int INF = 1000000000;
        vector<int> best(n + 1, INF);
        best[0] = 0;
        for (int end = 1; end <= n; end++)
            for (int start = 0; start < end; start++)
                if (can[start][end - 1] && best[start] + 1 < best[end])
                    best[end] = best[start] + 1;
        return best[n];
    }
};
