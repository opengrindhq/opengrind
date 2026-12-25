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
        vector<long long> power(n + 1, 1);
        for (int i = 1; i <= n; i++) {
            power[i] = power[i - 1] * 2 % MOD;
        }
        long long count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i; j < n; j++) {
                int ends = a[i] + a[j];
                if (ends > target) break;
                long long added = 1;
                if (i < j) {
                    int between = j - i - 1;
                    added = power[between];
                }
                count = (count + added) % MOD;
            }
        }
        return (int)count;
    }
};
