#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countGoodPartitions(vector<int>& nums) {
        const long long mod = 1000000007LL;
        int n = nums.size();
        unordered_set<int> left;
        long long ways = 1;
        for (int i = 0; i < n - 1; i++) {  // the gap just after position i
            left.insert(nums[i]);
            int twin = 0;  // a value found on both sides; 0 means none, since values start at 1
            for (int j = i + 1; j < n; j++) {
                if (left.count(nums[j])) {
                    twin = nums[j];
                    break;
                }
            }
            if (twin == 0) ways = ways * 2 % mod;
        }
        return (int)ways;
    }
};
