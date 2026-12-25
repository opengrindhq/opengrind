#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kConcatenationMaxSum(vector<int>& arr, int k) {
        const long long MOD = 1000000007LL;
        int n = (int)arr.size();
        long long best = 0, current = 0;
        for (int copy = 0; copy < k; copy++) {
            for (int place = 0; place < n; place++) {
                long long grown = current + arr[place];
                current = max(0LL, grown);  // below zero: restart at the empty block
                best = max(best, current);
            }
        }
        return (int)(best % MOD);
    }
};
