#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> quickSort(vector<int>& nums) {
        vector<int> a = nums;
        sortPiece(a, 0, (int)a.size() - 1);
        return a;
    }

private:
    void sortPiece(vector<int>& a, int lo, int hi) {
        while (lo < hi) {
            int pivot = a[hi];
            int i = lo;
            for (int j = lo; j < hi; j++) {
                if (a[j] < pivot) {
                    swap(a[i], a[j]);
                    i++;
                }
            }
            swap(a[i], a[hi]);
            int before = i - lo;
            int after = hi - i;
            // Recurse into the smaller side so the depth stays near log n; loop over the larger side.
            if (before < after) {
                sortPiece(a, lo, i - 1);
                lo = i + 1;
            } else {
                sortPiece(a, i + 1, hi);
                hi = i - 1;
            }
        }
    }
};
