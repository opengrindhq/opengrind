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
            int left = queries[k][0], right = queries[k][1], val = queries[k][2];
            for (int j = left; j <= right; j++) {
                bitset<1024> skip = reach[j];
                bitset<1024> take = reach[j] << val;
                reach[j] = skip | take;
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
