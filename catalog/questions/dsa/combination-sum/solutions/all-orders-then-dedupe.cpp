#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> combinationSum(vector<int>& candidates, int target) {
        set<vector<int>> found;
        vector<int> path;
        walk(candidates, target, path, found);
        return vector<vector<int>>(found.begin(), found.end());
    }

private:
    void walk(const vector<int>& candidates, int remaining, vector<int>& path, set<vector<int>>& found) {
        if (remaining == 0) {
            // Every order of one combination sorts the same way, so the set keeps it once.
            vector<int> combo = path;
            sort(combo.begin(), combo.end());
            found.insert(combo);
            return;
        }
        for (int c : candidates) {
            if (c <= remaining) {
                path.push_back(c);
                walk(candidates, remaining - c, path, found);
                path.pop_back();
            }
        }
    }
};
