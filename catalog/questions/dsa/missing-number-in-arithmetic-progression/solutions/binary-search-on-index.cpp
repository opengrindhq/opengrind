#include <vector>
using namespace std;

class Solution {
public:
    int missingNumber(vector<int>& arr) {
        int n = arr.size();
        long long first = arr[0];
        long long step = (arr[n - 1] - first) / n;  // n values seen plus one missing: n steps from first to last
        int lo = 0, hi = n - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            long long value = arr[mid];
            long long expected = first + mid * step;
            if (value == expected) {
                lo = mid + 1;  // nothing is missing up to mid
            } else {
                hi = mid;  // the gap is before mid, and mid may be the first value after it
            }
        }
        return (int)(first + lo * step);
    }
};
