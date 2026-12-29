#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minDifference(vector<int>& nums, vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto& query : queries) {
            int l = query[0], r = query[1];
            set<int> distinct(nums.begin() + l, nums.begin() + r + 1);
            vector<int> values(distinct.begin(), distinct.end()); // each different value once, in order
            int best = -1;
            for (int i = 0; i + 1 < (int)values.size(); i++) {
                int low = values[i], high = values[i + 1];
                int gap = high - low;
                if (best == -1 || gap < best) best = gap;
            }
            answers.push_back(best);
        }
        return answers;
    }
};
