#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> combinationSum2(vector<int>& candidates, int target) {
        sort(candidates.begin(), candidates.end());
        set<vector<int>> found;
        vector<int> chosen;
        walk(candidates, 0, target, chosen, found);
        return vector<vector<int>>(found.begin(), found.end());
    }

private:
    void walk(const vector<int>& candidates, int start, int remaining, vector<int>& chosen, set<vector<int>>& found) {
        if (remaining == 0) {
            found.insert(chosen);
            return;
        }
        for (int i = start; i < (int)candidates.size(); i++) {
            if (candidates[i] > remaining) {
                break;
            }
            chosen.push_back(candidates[i]);
            walk(candidates, i + 1, remaining - candidates[i], chosen, found);
            chosen.pop_back();
        }
    }
};
