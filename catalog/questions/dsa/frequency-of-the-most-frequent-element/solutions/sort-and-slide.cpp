#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequency(vector<int>& nums, int k) {
        vector<long long> values(nums.begin(), nums.end());
        sort(values.begin(), values.end());
        long long total = 0;
        int left = 0, best = 0;
        for (int right = 0; right < (int)values.size(); right++) {
            total += values[right];
            while (values[right] * (right - left + 1) - total > k) {
                total -= values[left];
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
