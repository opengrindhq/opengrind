#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequencyScore(vector<int>& nums, long long k) {
        vector<long long> a(nums.begin(), nums.end());
        sort(a.begin(), a.end());
        int n = a.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + a[i];
        int best = 0, left = 0;
        for (int right = 0; right < n; right++) {
            while (true) {
                int mid = (left + right) / 2;
                long long target = a[mid];
                long long cost = target * (mid - left) - (prefix[mid] - prefix[left])
                               + (prefix[right + 1] - prefix[mid + 1]) - target * (right - mid);
                if (cost <= k) break;
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
