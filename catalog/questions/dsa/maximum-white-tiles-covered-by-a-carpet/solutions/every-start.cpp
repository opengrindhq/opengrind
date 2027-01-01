#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumWhiteTiles(vector<vector<int>>& tiles, int carpetLen) {
        long long best = 0;
        for (const auto& first : tiles) {
            long long start = first[0];
            long long end = start + carpetLen - 1;
            long long covered = 0;
            for (const auto& range : tiles) {
                long long lo = range[0], hi = range[1];
                if (hi < start || lo > end) continue;
                covered += min(hi, end) - max(lo, start) + 1;
            }
            best = max(best, covered);
        }
        return (int)best;
    }
};
