#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequencyScore(vector<int>& nums, long long k) {
        vector<long long> a(nums.begin(), nums.end());
        sort(a.begin(), a.end());
        int n = a.size();
        int best = 0;
        for (int left = 0; left < n; left++) {
            int size = 0;
            for (int right = left; right < n; right++) {
                // The cheapest level for a[left..right] is its middle value.
                long long target = a[(left + right) / 2];
                long long cost = 0;
                for (int i = left; i <= right; i++) cost += llabs(a[i] - target);
                if (cost > k) break;  // a wider group never costs less
                size = right - left + 1;
            }
            best = max(best, size);
        }
        return best;
    }
};
