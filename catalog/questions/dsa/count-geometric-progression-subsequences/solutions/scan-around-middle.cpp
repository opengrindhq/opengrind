#include <vector>
using namespace std;

class Solution {
public:
    int countGp(vector<int>& nums, int ratio) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        long long total = 0;
        for (int j = 0; j < n; j++) {
            vector<int> firsts;
            for (int i = 0; i < j; i++) {
                if ((long long)nums[i] * ratio == nums[j]) firsts.push_back(i);
            }
            vector<int> lasts;
            for (int k = j + 1; k < n; k++) {
                if (nums[k] == (long long)nums[j] * ratio) lasts.push_back(k);
            }
            long long before = firsts.size();
            long long after = lasts.size();
            long long made = before * after;
            total = (total + made) % MOD;
        }
        return (int)total;
    }
};
