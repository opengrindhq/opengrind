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
                // The last play is a song's first play: j - 1 songs were used before it.
                long long fewer = ways[i - 1][j - 1];
                int unused = n - (j - 1);
                long long fresh = fewer * unused;
                // Or a replay: the same j songs were used, and the k latest are too recent.
                long long same = ways[i - 1][j];
                int allowed = max(j - k, 0);
                long long replay = same * allowed;
                long long total = (fresh + replay) % MOD;
                ways[i][j] = total;
            }
        }
        return (int)ways[goal][n];
    }
};
