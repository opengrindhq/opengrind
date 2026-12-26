#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int rangeSum(vector<int>& nums, int n, int left, int right) {
        const long long MOD = 1000000007LL;
        int largest = 0;  // no piece adds up to more than the whole array
        for (int x : nums) largest += x;
        vector<long long> count(largest + 1, 0);
        for (int i = 0; i < n; i++) {
            int total = 0;
            for (int j = i; j < n; j++) {
                total += nums[j];
                count[total]++;
            }
        }
        // Walk the values in order. Value v fills positions first to last of the sorted list.
        long long seen = 0, answer = 0;
        for (int v = 1; v <= largest; v++) {
            long long c = count[v];
            if (c == 0) continue;
            long long first = seen + 1;
            long long last = seen + c;
            long long lo = max(first, (long long)left);
            long long hi = min(last, (long long)right);
            if (lo <= hi) {
                long long inside = hi - lo + 1;
                answer += v * inside;
            }
            seen = last;
        }
        return (int)(answer % MOD);
    }
};
