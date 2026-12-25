#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> isArraySpecial(vector<int>& nums, vector<vector<int>>& queries) {
        vector<bool> answers;
        for (const vector<int>& query : queries) {
            int left = query[0], right = query[1];
            bool special = true;
            for (int i = left + 1; i <= right; i++) {
                int prev = nums[i - 1];
                int cur = nums[i];
                bool sameParity = (cur - prev) % 2 == 0;
                if (sameParity) {
                    special = false;
                }
            }
            answers.push_back(special);
        }
        return answers;
    }
};
