#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int medianOfUniquenessArray(vector<int>& nums) {
        int n = nums.size();
        int size = *max_element(nums.begin(), nums.end()) + 1;
        long long subarrays = (long long)n * (n + 1) / 2;
        // The median's place in the sorted list, counted from 1: the smaller of two middle entries.
        long long place = (subarrays - 1) / 2 + 1;

        int low = 1, high = unordered_set<int>(nums.begin(), nums.end()).size();
        while (low < high) {
            int mid = (low + high) / 2;
            // Count the subarrays with at most mid different values.
            vector<int> seen(size, 0);
            int distinct = 0, left = 0;
            long long count = 0;
            for (int right = 0; right < n; right++) {
                int x = nums[right];
                if (seen[x] == 0) distinct++;
                seen[x]++;
                while (distinct > mid) {
                    int gone = nums[left];
                    seen[gone]--;
                    if (seen[gone] == 0) distinct--;
                    left++;
                }
                int width = right - left + 1;
                count += width;
            }
            if (count >= place) high = mid;
            else low = mid + 1;
        }
        return low;
    }
};
