#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestTrimmedNumbers(vector<string>& nums, vector<vector<int>>& queries) {
        vector<int> answer;
        for (auto& query : queries) {
            int k = query[0], trim = query[1];
            vector<pair<string, int>> pairs;
            for (int i = 0; i < (int)nums.size(); i++) {
                pairs.push_back({nums[i].substr(nums[i].size() - trim), i});
            }
            // Strings of one length compare like the numbers they stand for; equal ones fall back to the index.
            sort(pairs.begin(), pairs.end());
            auto [trimmed, index] = pairs[k - 1];
            answer.push_back(index);
        }
        return answer;
    }
};
