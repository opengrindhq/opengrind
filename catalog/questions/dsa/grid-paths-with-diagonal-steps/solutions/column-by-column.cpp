#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPaths(int w, int h, int a, int b) {
        const long long mod = 1000000007LL;
        vector<vector<long long>> ways(w, vector<long long>(h, 0)), back(w, vector<long long>(h, 0));
        ways[0][0] = 1;
        for (int x = 1; x < w; x++) {
            for (int y = 0; y < h; y++) {
                long long total = 0;
                for (int py = y - 1; py <= y + 1; py++)
                    if (py >= 0 && py < h) total += ways[x - 1][py];
                ways[x][y] = total % mod;
            }
        }
        back[w - 1][0] = 1;
        for (int x = w - 2; x >= 0; x--) {
            for (int y = 0; y < h; y++) {
                long long total = 0;
                for (int ny = y - 1; ny <= y + 1; ny++)
                    if (ny >= 0 && ny < h) total += back[x + 1][ny];
                back[x][y] = total % mod;
            }
        }
        return {(int)ways[w - 1][0], (int)(ways[a][b] * back[a][b] % mod)};
    }
};
