#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int countRoutes(vector<int>& locations, int start, int finish, int fuel) {
        const long long MOD = 1000000007LL;
        int n = locations.size();
        vector<vector<long long>> ways(fuel + 1, vector<long long>(n, 0));
        for (int f = 0; f <= fuel; f++) {
            for (int c = 0; c < n; c++) {
                long long total = (c == finish) ? 1 : 0;
                for (int j = 0; j < n; j++) {
                    int d = abs(locations[c] - locations[j]);
                    if (j != c && d <= f) total += ways[f - d][j];
                }
                ways[f][c] = total % MOD;
            }
        }
        return (int)ways[fuel][start];
    }
};
