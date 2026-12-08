#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int rangeSum(vector<int>& nums, int n, int left, int right) {
        const long long MOD = 1000000007LL;
        int total = 0;
        for (int x : nums) total += x;
        vector<long long> count(total + 1, 0);
        for (int i = 0; i < n; i++) {
            int sum = 0;
            for (int j = i; j < n; j++) {
                sum += nums[j];
                count[sum]++;
            }
        }
        // Value v fills the positions seen+1 .. seen+c in the sorted list.
        long long seen = 0, answer = 0;
        for (int v = 1; v <= total; v++) {
            long long c = count[v];
            if (c == 0) continue;
            long long lo = max(seen + 1, (long long)left);
            long long hi = min(seen + c, (long long)right);
            if (lo <= hi) answer += (long long)v * (hi - lo + 1);
            seen += c;
        }
        return (int)(answer % MOD);
    }
};
