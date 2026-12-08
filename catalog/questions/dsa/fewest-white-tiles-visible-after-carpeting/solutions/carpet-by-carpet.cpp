#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumWhiteTiles(string floor, int numCarpets, int carpetLen) {
        int n = floor.size();
        // best[i]: fewest visible white tiles among the first i tiles, with the carpets placed so far.
        vector<int> best(n + 1, 0);
        for (int i = 0; i < n; i++) best[i + 1] = best[i] + (floor[i] == '1');
        for (int c = 0; c < numCarpets; c++) {
            vector<int> next(n + 1, 0);
            for (int i = 1; i <= n; i++) {
                next[i] = min(next[i - 1] + (floor[i - 1] == '1'), best[max(0, i - carpetLen)]);
            }
            best = next;
        }
        return best[n];
    }
};
