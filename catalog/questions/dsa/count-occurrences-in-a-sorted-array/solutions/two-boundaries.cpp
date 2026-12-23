#include <vector>
using namespace std;

class Solution {
public:
    int countOccurrences(vector<int>& arr, int target) {
        // The first position whose value is at least x, or arr.size() if there is none.
        auto firstAtLeast = [&](int x) {
            int lo = 0, hi = arr.size();
            while (lo < hi) {
                int mid = lo + (hi - lo) / 2;
                int value = arr[mid];
                if (value < x) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        };
        int start = firstAtLeast(target);    // how many values are below target
        int end = firstAtLeast(target + 1);  // how many values are target or less
        return end - start;
    }
};
