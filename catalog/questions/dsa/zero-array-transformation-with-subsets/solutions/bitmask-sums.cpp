#include <bitset>
#include <vector>
using namespace std;

class Solution {
public:
    int minZeroArray(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        // reach[j][s] is set when some choice of queries so far lowers position j by exactly s.
        vector<bitset<1024>> reach(n);
        for (int j = 0; j < n; j++) reach[j][0] = 1;
        if (allDone(nums, reach)) return 0;
        for (int k = 0; k < (int)queries.size(); k++) {
            for (int j = queries[k][0]; j <= queries[k][1]; j++) {
                reach[j] |= reach[j] << queries[k][2];
            }
            if (allDone(nums, reach)) return k + 1;
        }
        return -1;
    }

private:
    static bool allDone(const vector<int>& nums, const vector<bitset<1024>>& reach) {
        for (int j = 0; j < (int)nums.size(); j++) {
            if (!reach[j][nums[j]]) return false;
        }
        return true;
    }
};
