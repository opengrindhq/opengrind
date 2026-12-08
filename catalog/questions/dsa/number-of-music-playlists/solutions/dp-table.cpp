#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numMusicPlaylists(int n, int goal, int k) {
        const long long MOD = 1000000007LL;
        // ways[i][j]: playlists of i plays that use exactly j different songs.
        vector<vector<long long>> ways(goal + 1, vector<long long>(n + 1, 0));
        ways[0][0] = 1;
        for (int i = 1; i <= goal; i++) {
            for (int j = 1; j <= min(i, n); j++) {
                long long fresh = ways[i - 1][j - 1] * (n - j + 1) % MOD;
                long long replay = ways[i - 1][j] * max(j - k, 0) % MOD;
                ways[i][j] = (fresh + replay) % MOD;
            }
        }
        return (int)ways[goal][n];
    }
};
