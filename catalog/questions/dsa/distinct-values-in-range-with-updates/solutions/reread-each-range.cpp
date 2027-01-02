#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctInRanges(vector<int>& nums, vector<vector<int>>& ops) {
        vector<int> arr(1, 0);  // positions start at 1, so slot 0 is unused
        arr.insert(arr.end(), nums.begin(), nums.end());
        vector<int> answers;
        for (auto& op : ops) {
            if (op[0] == 1) {
                int l = op[1], r = op[2];
                unordered_set<int> seen(arr.begin() + l, arr.begin() + r + 1);
                int distinct = (int)seen.size();
                answers.push_back(distinct);
            } else {
                int p = op[1], newVal = op[2];
                arr[p] = newVal;
            }
        }
        return answers;
    }
};
