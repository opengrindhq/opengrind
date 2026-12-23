#include <vector>
using namespace std;

class Solution {
public:
    int findKthPositive(vector<int>& arr, int k) {
        int lo = 0, hi = (int)arr.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            // From 1 to value there are value numbers, and listed of them are in arr.
            int value = arr[mid];
            int listed = mid + 1;
            int missing = value - listed;
            if (missing < k) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        // Up to the answer there are k missing numbers and lo listed ones.
        int answer = k + lo;
        return answer;
    }
};
