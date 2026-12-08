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
            int total = arr[left] + arr[right];
            int gap = abs(total - x);
            if (gap < bestGap) {
                bestGap = gap;
                best = {arr[left], arr[right]};
            }
            if (total < x) {
                left++;
            } else if (total > x) {
                right--;
            } else {
                break;
            }
        }
        return best;
    }
};
