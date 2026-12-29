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
                long long fromBelow = below[j];
                long long fromLeft = j > 0 ? row[j - 1] : 0;
                long long paths = (start + fromBelow + fromLeft) % MOD;
                if (j == n - 1) {
                    // Paths stop here: add them to the answer, and leave row[j] at 0 so none climb on.
                    answer = (answer + paths) % MOD;
                } else {
                    row[j] = paths;
                }
            }
            below = row;
        }
        return (int)answer;
    }
};
