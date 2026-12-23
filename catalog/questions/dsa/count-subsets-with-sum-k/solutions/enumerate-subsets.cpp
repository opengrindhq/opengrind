#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubsets(vector<int>& arr, int k) {
        const long long MOD = 1000000007LL;
        // Only short lists can finish, so 62 bits are plenty.
        int n = min((int)arr.size(), 62);
        long long choices = 1LL << n;
        long long count = 0;
        for (long long mask = 0; mask < choices; mask++) {
            // Each bit of mask says whether that position is in the subset.
            vector<int> chosen;
            for (int i = 0; i < n; i++)
                if (mask >> i & 1) chosen.push_back(i);
            int s = 0;
            for (int i : chosen) s += arr[i];
            if (s == k) count++;
        }
        return (int)(count % MOD);
    }
};
