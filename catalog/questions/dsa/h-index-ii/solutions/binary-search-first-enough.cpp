#include <vector>
using namespace std;

class Solution {
public:
    int hIndex(vector<int>& citations) {
        int n = (int)citations.size();
        int lo = 0, hi = n;  // the first position that passes the test lies in [lo, hi]
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            // Once this passes at a position, it passes at every later one, because the list is sorted.
            if (citations[mid] >= n - mid) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return n - lo;
    }
};
