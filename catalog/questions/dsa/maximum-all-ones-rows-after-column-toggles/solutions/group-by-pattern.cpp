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
        for (const auto& entry : counts) {
            int zeros = (int)count(entry.first.begin(), entry.first.end(), 0);
            if (zeros <= k && (k - zeros) % 2 == 0) {
                best = max(best, entry.second);
            }
        }
        return best;
    }
};
