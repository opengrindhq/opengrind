#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int countRoutes(vector<int>& locations, int start, int finish, int fuel) {
        const long long MOD = 1000000007LL;
        int n = locations.size();
        // ways[f][c]: routes from city c to finish that burn at most f fuel.
        vector<vector<long long>> ways(fuel + 1, vector<long long>(n, 0));
        for (int f = 0; f <= fuel; f++) {
            for (int c = 0; c < n; c++) {
                long long total = (c == finish) ? 1 : 0;  // the route that stops here
                for (int j = 0; j < n; j++) {
                    int d = abs(locations[c] - locations[j]);
                    // d is at least 1, so row f - d is final
                    if (j != c && d <= f) total += ways[f - d][j];
                }
                ways[f][c] = total % MOD;
            }
        }
        return (int)ways[fuel][start];
    }
};
