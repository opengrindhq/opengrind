#include <cstdlib>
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
            int firstGap = abs(x - first);
            int afterGap = abs(after - x);
            if (firstGap > afterGap) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return vector<int>(arr.begin() + lo, arr.begin() + lo + k);
    }
};
