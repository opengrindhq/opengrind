#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumWhiteTiles(string floor, int numCarpets, int carpetLen) {
        int n = floor.size();
        // bare[i]: white tiles among the first i tiles, with no carpet down.
        vector<int> bare(n + 1, 0);
        for (int i = 1; i <= n; i++) bare[i] = bare[i - 1] + (floor[i - 1] == '1');
        // best[i]: fewest visible white tiles among the first i tiles, with the carpets placed so far.
        vector<int> best = bare;
        for (int carpet = 1; carpet <= numCarpets; carpet++) {
            vector<int> next(n + 1, 0);
            for (int i = 1; i <= n; i++) {
                int tile = floor[i - 1] == '1' ? 1 : 0;
                int leave = next[i - 1] + tile;     // no carpet on the last of the i tiles
                int start = max(0, i - carpetLen);  // a carpet ends on it: the tiles before the carpet
                int cover = best[start];
                int fewest = min(leave, cover);
                next[i] = fewest;
            }
            best = next;
        }
        return best[n];
    }
};
