#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequency(vector<int>& nums, int k) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        long long total = 0;
        int left = 0, best = 0;
        for (int right = 0; right < (int)values.size(); right++) {
            long long target = values[right];
            total += target;
            int size = right - left + 1;
            // The steps to raise every value in the window to the target, its largest value.
            long long cost = target * size - total;
            while (cost > k) {
                total -= values[left];
                left++;
                size--;
                cost = target * size - total;
            }
            best = max(best, size);
        }
        return best;
    }
};
