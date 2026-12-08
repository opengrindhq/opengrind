#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int mostCommonPrime(vector<vector<int>>& mat) {
        int rows = mat.size(), cols = mat[0].size();
        map<long long, int> counts;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++) {
                        if (dr == 0 && dc == 0) continue;
                        long long value = 0;
                        int y = r, x = c;
                        while (y >= 0 && y < rows && x >= 0 && x < cols) {
                            value = value * 10 + mat[y][x];
                            y += dr;
                            x += dc;
                            bool prime = value > 10;
                            for (long long d = 2; prime && d * d <= value; d++)
                                if (value % d == 0) prime = false;
                            if (prime) counts[value]++;
                        }
                    }
        int best = -1, bestCount = 0;
        for (auto &kv : counts) {
            if (kv.second > bestCount || (kv.second == bestCount && kv.first > best)) {
                best = kv.first;
                bestCount = kv.second;
            }
        }
        return best;
    }
};
