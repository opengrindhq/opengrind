#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> getFactors(int n) {
        vector<vector<int>> result;
        vector<int> path;
        walk(n, 2, path, result);
        return result;
    }

private:
    void walk(int left, int smallest, vector<int>& path, vector<vector<int>>& result) {
        // A factor past the square root would leave a partner smaller than itself: out of order.
        int last = (int)sqrt((double)left);
        for (int f = smallest; f <= last; f++) {
            if (left % f != 0) continue;
            int rest = left / f;
            vector<int> combo = path;
            combo.push_back(f);
            combo.push_back(rest);
            result.push_back(combo);
            path.push_back(f);
            // Pass f, not f + 1: the same factor may be used again, but never a smaller one.
            walk(rest, f, path, result);
            path.pop_back();
        }
    }
};
