#include <vector>
using namespace std;

class Solution {
public:
    int countOccurrences(vector<int>& arr, int target) {
        auto firstAtLeast = [&](int v) {
            int lo = 0, hi = arr.size();
            while (lo < hi) {
                int mid = lo + (hi - lo) / 2;
                if (arr[mid] < v) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        };
        return firstAtLeast(target + 1) - firstAtLeast(target);
    }
};
