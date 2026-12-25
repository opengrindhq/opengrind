#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> getFactors(int n) {
        set<vector<int>> found;
        vector<int> path;
        walk(n, path, found);
        return vector<vector<int>>(found.begin(), found.end());
    }

private:
    void walk(int left, vector<int>& path, set<vector<int>>& found) {
        for (int f = 2; f < left; f++) {
            if (left % f != 0) continue;
            int rest = left / f;
            // Every order of one combination sorts the same way, so the set keeps it once.
            vector<int> combo = path;
            combo.push_back(f);
            combo.push_back(rest);
            sort(combo.begin(), combo.end());
            found.insert(combo);
            path.push_back(f);
            walk(rest, path, found);
            path.pop_back();
        }
    }
};
