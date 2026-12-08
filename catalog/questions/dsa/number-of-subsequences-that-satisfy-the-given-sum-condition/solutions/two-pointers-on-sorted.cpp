#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numSubseq(vector<int>& nums, int target) {
        const long long MOD = 1000000007LL;
        vector<int> a(nums.begin(), nums.end());
        sort(a.begin(), a.end());
        int n = a.size();
        vector<long long> power(n, 1);
        for (int i = 1; i < n; i++) {
            power[i] = power[i - 1] * 2 % MOD;
        }
        long long count = 0;
        int left = 0, right = n - 1;
        while (left <= right) {
            if (a[left] + a[right] <= target) {
                count = (count + power[right - left]) % MOD;
                left++;
            } else {
                right--;
            }
        }
        return (int)count;
    }
};
