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
        for (int f = smallest; f * f <= left; f++) {
            if (left % f != 0) continue;
            vector<int> combo = path;
            combo.push_back(f);
            combo.push_back(left / f);
            result.push_back(combo);
            path.push_back(f);
            walk(left / f, f, path, result);
            path.pop_back();
        }
    }
};
