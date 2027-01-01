#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> countBlackBlocks(int m, int n, vector<vector<int>>& coordinates) {
        long long rows = m - 1, cols = n - 1;  // a block's top-left corner fits in this many rows and columns
        // Key is the block's top-left cell as a single number; value is how many black cells it holds.
        unordered_map<long long, int> touched;
        for (const auto& cell : coordinates) {
            int x = cell[0], y = cell[1];
            for (int cx = x - 1; cx <= x; cx++) {
                for (int cy = y - 1; cy <= y; cy++) {
                    if (cx >= 0 && cx < rows && cy >= 0 && cy < cols) {
                        long long key = (long long)cx * n + cy;
                        int tally = touched[key] + 1;
                        touched[key] = tally;
                    }
                }
            }
        }
        vector<long long> arr(5, 0);
        for (const auto& kv : touched) arr[kv.second]++;
        long long withBlack = 0;  // blocks that hold at least one black cell
        for (int held = 1; held <= 4; held++) withBlack += arr[held];
        arr[0] = rows * cols - withBlack;
        return arr;
    }
};
