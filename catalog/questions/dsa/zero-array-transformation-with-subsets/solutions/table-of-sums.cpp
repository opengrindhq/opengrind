#include <vector>
using namespace std;

class Solution {
public:
    int minZeroArray(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        // reach[j][s] is true when some choice of queries so far lowers position j by exactly s.
        vector<vector<bool>> reach(n);
        for (int j = 0; j < n; j++) {
            reach[j].assign(nums[j] + 1, false);
            reach[j][0] = true;
        }
        if (allDone(nums, reach)) return 0;
        for (int k = 0; k < (int)queries.size(); k++) {
            int left = queries[k][0], right = queries[k][1], val = queries[k][2];
            for (int j = left; j <= right; j++) {
                vector<bool>& row = reach[j];
                // Downwards, so this query is counted at most once for each position.
                for (int s = nums[j]; s >= val; s--) {
                    int rest = s - val;
                    if (row[rest]) row[s] = true;
                }
            }
            if (allDone(nums, reach)) return k + 1;
        }
        return -1;
    }

private:
    static bool allDone(const vector<int>& nums, const vector<vector<bool>>& reach) {
        for (int j = 0; j < (int)nums.size(); j++) {
            if (!reach[j][nums[j]]) return false;
        }
        return true;
    }
};
