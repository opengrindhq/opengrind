#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFullRows(vector<vector<int>>& matrix, int k) {
        map<vector<int>, int> counts;
        for (const auto& row : matrix) {
            counts[row]++;
        }
        int best = 0;
        for (const auto& [pattern, copies] : counts) {
            int zeros = (int)count(pattern.begin(), pattern.end(), 0);
            int leftover = k - zeros;
            int odd = leftover % 2;
            // Spare toggles cancel only in pairs, two on the same column.
            if (leftover >= 0 && odd == 0) {
                best = max(best, copies);
            }
        }
        return best;
    }
};
