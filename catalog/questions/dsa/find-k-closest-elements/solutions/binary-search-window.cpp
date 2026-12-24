#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findClosestElements(vector<int>& arr, int k, int x) {
        int lo = 0, hi = (int)arr.size() - k;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int first = arr[mid];
            int after = arr[mid + k];
            // No abs: when both values are equal and below x, the search must move right.
            int firstGap = x - first;
            int afterGap = after - x;
            if (firstGap > afterGap) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return vector<int>(arr.begin() + lo, arr.begin() + lo + k);
    }
};
