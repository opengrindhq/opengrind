#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> closestPairSum(vector<int>& arr, int x) {
        int left = 0, right = (int)arr.size() - 1;
        vector<int> best;
        int bestGap = INT_MAX;
        while (left < right) {
            int low = arr[left], high = arr[right];  // the smallest and largest values still in play
            int total = low + high;
            int gap = abs(total - x);
            if (gap < bestGap) {
                bestGap = gap;
                best = {low, high};
            }
            if (total < x) {
                left++;  // low with any other partner sums no higher
            } else if (total > x) {
                right--;  // high with any other partner sums no lower
            } else {
                break;  // a gap of 0 can't be beaten
            }
        }
        return best;
    }
};
