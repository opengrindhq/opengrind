#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFullRows(vector<vector<int>>& matrix, int k) {
        int best = 0;
        for (const auto& row : matrix) {
            int zeros = (int)count(row.begin(), row.end(), 0);
            if (zeros <= k && (k - zeros) % 2 == 0) {
                int same = 0;
                for (const auto& other : matrix) {
                    if (other == row) same++;
                }
                best = max(best, same);
            }
        }
        return best;
    }
};
