#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> countBlackBlocks(int m, int n, vector<vector<int>>& coordinates) {
        // Each black cell is kept as a single number, row * n + column.
        unordered_set<long long> black;
        for (const auto& cell : coordinates) black.insert((long long)cell[0] * n + cell[1]);
        vector<long long> arr(5, 0);
        for (long long x = 0; x < m - 1; x++) {
            for (long long y = 0; y < n - 1; y++) {
                int count = black.count(x * n + y) + black.count((x + 1) * n + y)
                          + black.count(x * n + y + 1) + black.count((x + 1) * n + y + 1);
                arr[count]++;
            }
        }
        return arr;
    }
};
