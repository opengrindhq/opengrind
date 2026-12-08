#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> combinationSum(vector<int>& candidates, int target) {
        vector<int> ordered = candidates;
        sort(ordered.begin(), ordered.end());
        vector<vector<int>> result;
        vector<int> path;
        search(ordered, 0, target, path, result);
        return result;
    }

private:
    void search(const vector<int>& ordered, int start, int remaining,
                vector<int>& path, vector<vector<int>>& result) {
        if (remaining == 0) {
            result.push_back(path);
            return;
        }
        for (int i = start; i < (int)ordered.size(); i++) {
            int c = ordered[i];
            if (c > remaining) {
                break;
            }
            path.push_back(c);
            // Pass i, not i + 1: the same candidate may be picked again, but earlier ones are never revisited.
            search(ordered, i, remaining - c, path, result);
            path.pop_back();
        }
    }
};
