#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequencyScore(vector<int>& nums, long long k) {
        vector<long long> a(nums.begin(), nums.end());
        sort(a.begin(), a.end());
        int n = a.size();
        vector<long long> prefix(n + 1, 0);  // prefix[i] is the sum of the first i values
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + a[i];
        int best = 0, left = 0;
        for (int right = 0; right < n; right++) {
            int size;
            while (true) {
                // moving every value in a[left..right] to the middle one is the cheapest way to equalise them
                size = right - left + 1;
                int mid = (left + right) / 2;
                long long target = a[mid];
                int before = mid - left;
                int after = right - mid;
                // what the values before and after the middle add up to
                long long low = prefix[mid] - prefix[left];
                long long high = prefix[right + 1] - prefix[mid + 1];
                long long up = target * before - low;
                long long down = high - target * after;
                long long cost = up + down;
                if (cost <= k) break;
                left++;
            }
            best = max(best, size);
        }
        return best;
    }
};
