#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int findBestValue(vector<int>& arr, int target) {
        auto totalAt = [&](int value) {
            long long total = 0;
            for (int a : arr) total += min(a, value);
            return total;
        };
        // Find the smallest value whose total reaches the target, or the largest number if none does.
        int low = 0, high = *max_element(arr.begin(), arr.end());
        while (low < high) {
            int mid = (low + high) / 2;
            long long total = totalAt(mid);
            if (total >= target) high = mid;
            else low = mid + 1;
        }
        // The value just below may be closer, or just as close, and then the smaller one wins.
        if (low > 0) {
            long long below = totalAt(low - 1);
            long long belowGap = llabs(below - target);
            long long atLow = totalAt(low);
            long long lowGap = llabs(atLow - target);
            if (belowGap <= lowGap) return low - 1;
        }
        return low;
    }
};
