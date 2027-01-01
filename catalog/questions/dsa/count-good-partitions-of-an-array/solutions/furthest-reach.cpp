#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countGoodPartitions(vector<int>& nums) {
        const long long mod = 1000000007LL;
        int n = nums.size();
        unordered_map<int, int> last;
        for (int i = 0; i < n; i++) last[nums[i]] = i;
        int reach = -1, spots = 0;
        for (int i = 0; i < n; i++) {
            int end = last[nums[i]];
            reach = max(reach, end);
            if (reach == i) spots++;
        }
        int gaps = spots - 1;  // the last spot is the end of the array, not a gap
        long long result = 1;
        for (int i = 0; i < gaps; i++) result = result * 2 % mod;
        return (int)result;
    }
};
