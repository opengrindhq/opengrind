#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPaths(vector<string>& grid) {
        int n = grid.size();
        const long long MOD = 1000000007LL;
        vector<long long> below(n, 0);
        long long answer = 0;
        for (int i = n - 1; i >= 0; i--) {
            vector<long long> row(n, 0);
            for (int j = 0; j < n; j++) {
                if (grid[i][j] == '#') continue;
                long long start = (i == n - 1) ? 1 : 0;
                long long fromLeft = j > 0 ? row[j - 1] : 0;
                if (j == n - 1) {
                    answer = (answer + start + fromLeft) % MOD;
                } else {
                    row[j] = (start + below[j] + fromLeft) % MOD;
                }
            }
            below = row;
        }
        return (int)answer;
    }
};
