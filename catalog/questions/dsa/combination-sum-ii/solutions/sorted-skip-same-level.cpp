#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> combinationSum2(vector<int>& candidates, int target) {
        sort(candidates.begin(), candidates.end());
        vector<vector<int>> result;
        vector<int> chosen;
        walk(candidates, 0, target, chosen, result);
        return result;
    }

    void walk(const vector<int>& candidates, int start, int remaining, vector<int>& chosen, vector<vector<int>>& result) {
        if (remaining == 0) {
            result.push_back(chosen);
            return;
        }
        for (int i = start; i < (int)candidates.size(); i++) {
            if (i > start && candidates[i] == candidates[i - 1]) {
                continue;
            }
            if (candidates[i] > remaining) {
                break;
            }
            chosen.push_back(candidates[i]);
            walk(candidates, i + 1, remaining - candidates[i], chosen, result);
            chosen.pop_back();
        }
    }
};
