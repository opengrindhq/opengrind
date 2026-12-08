#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int medianOfUniquenessArray(vector<int>& nums) {
        int n = nums.size();
        int size = 1;
        for (int x : nums) size = max(size, x + 1);
        vector<char> present(size, 0);
        int distinct = 0;
        for (int x : nums) {
            if (!present[x]) {
                present[x] = 1;
                distinct++;
            }
        }
        long long total = (long long)n * (n + 1) / 2;
        // The median's place in the sorted list, counted from 1: the smaller of two middle entries.
        long long target = (total - 1) / 2 + 1;
        int low = 1, high = distinct;
        while (low < high) {
            int mid = (low + high) / 2;
            vector<int> seen(size, 0);
            int have = 0, left = 0;
            long long count = 0;
            for (int right = 0; right < n; right++) {
                if (seen[nums[right]] == 0) have++;
                seen[nums[right]]++;
                while (have > mid) {
                    int y = nums[left];
                    seen[y]--;
                    if (seen[y] == 0) have--;
                    left++;
                }
                count += right - left + 1;
            }
            if (count >= target) high = mid;
            else low = mid + 1;
        }
        return low;
    }
};
