#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int findBestValue(vector<int>& arr, int target) {
        auto totalAt = [&](long long value) {
            long long total = 0;
            for (int a : arr) total += min<long long>(a, value);
            return total;
        };
        long long low = 0, high = *max_element(arr.begin(), arr.end());
        while (low < high) {
            long long mid = (low + high) / 2;
            if (totalAt(mid) >= target) high = mid;
            else low = mid + 1;
        }
        if (low > 0 && llabs(totalAt(low - 1) - target) <= llabs(totalAt(low) - target)) {
            return (int)(low - 1);
        }
        return (int)low;
    }
};
