#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> allUniqueInRanges(vector<int>& nums, vector<vector<int>>& queries) {
        vector<bool> answers;
        for (auto& query : queries) {
            int l = query[0], r = query[1];
            int length = r - l + 1;
            unordered_set<int> seen(nums.begin() + l, nums.begin() + r + 1);  // a set keeps each value once
            answers.push_back((int)seen.size() == length);
        }
        return answers;
    }
};
