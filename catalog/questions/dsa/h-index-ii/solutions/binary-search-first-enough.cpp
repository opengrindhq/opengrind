#include <vector>
using namespace std;

class Solution {
public:
    int hIndex(vector<int>& citations) {
        int n = (int)citations.size();
        int lo = 0, hi = n;  // the first position that passes the test lies in [lo, hi]; n means none passes
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int papers = n - mid;  // the papers from mid to the end; the paper at mid has the fewest citations of them
            // Once this passes at a position, it passes at every later one, because the list is sorted.
            if (citations[mid] >= papers) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return n - lo;
    }
};
