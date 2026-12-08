#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minSmoke(vector<int>& colors) {
        int n = colors.size();
        vector<int> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + colors[i];
        auto color = [&](int i, int j) { return (prefix[j + 1] - prefix[i]) % 100; };
        vector<vector<int>> best(n, vector<int>(n, 0));
        for (int len = 2; len <= n; len++) {
            for (int i = 0; i + len - 1 < n; i++) {
                int j = i + len - 1;
                int b = INT_MAX;
                for (int k = i; k < j; k++) {
                    int c = best[i][k] + best[k + 1][j] + color(i, k) * color(k + 1, j);
                    if (c < b) b = c;
                }
                best[i][j] = b;
            }
        }
        return best[0][n - 1];
    }
};
