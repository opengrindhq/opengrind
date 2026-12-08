#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestTrimmedNumbers(vector<string>& nums, vector<vector<int>>& queries) {
        vector<int> answer;
        for (auto& query : queries) {
            int k = query[0], trim = query[1];
            vector<int> order(nums.size());
            iota(order.begin(), order.end(), 0);
            sort(order.begin(), order.end(), [&](int a, int b) {
                string sa = nums[a].substr(nums[a].size() - trim);
                string sb = nums[b].substr(nums[b].size() - trim);
                if (sa != sb) return sa < sb;
                return a < b;
            });
            answer.push_back(order[k - 1]);
        }
        return answer;
    }
};
