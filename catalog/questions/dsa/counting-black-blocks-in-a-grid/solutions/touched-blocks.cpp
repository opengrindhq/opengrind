#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> countBlackBlocks(int m, int n, vector<vector<int>>& coordinates) {
        // Key is the block's top-left cell as a single number; value is how many black cells it holds.
        map<long long, int> touched;
        for (const auto& cell : coordinates) {
            int x = cell[0], y = cell[1];
            for (int cx = x - 1; cx <= x; cx++) {
                for (int cy = y - 1; cy <= y; cy++) {
                    if (cx >= 0 && cx < m - 1 && cy >= 0 && cy < n - 1) {
                        touched[(long long)cx * n + cy]++;
                    }
                }
            }
        }
        vector<long long> arr(5, 0);
        for (const auto& kv : touched) arr[kv.second]++;
        arr[0] = (long long)(m - 1) * (n - 1) - arr[1] - arr[2] - arr[3] - arr[4];
        return arr;
    }
};
