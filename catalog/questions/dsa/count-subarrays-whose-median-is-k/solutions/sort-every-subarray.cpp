#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, int k) {
        int n = nums.size();
        long long count = 0;
        for (int left = 0; left < n; left++) {
            for (int right = left; right < n; right++) {
                vector<int> ordered(nums.begin() + left, nums.begin() + right + 1);
                sort(ordered.begin(), ordered.end());
                int size = right - left + 1;
                // The middle place. For an even size this is the left of the two middle places.
                int middle = (size - 1) / 2;
                int median = ordered[middle];
                if (median == k) {
                    count++;
                }
            }
        }
        return count;
    }
};
