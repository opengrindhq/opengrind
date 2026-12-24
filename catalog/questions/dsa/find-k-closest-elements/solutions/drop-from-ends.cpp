#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findClosestElements(vector<int>& arr, int k, int x) {
        int left = 0, right = (int)arr.size() - 1;
        while (right - left + 1 > k) {
            int first = arr[left], last = arr[right];
            int firstGap = abs(first - x);
            int lastGap = abs(last - x);
            // The farther end value goes. On a tie the larger one, at the right end, goes.
            if (firstGap > lastGap) {
                left++;
            } else {
                right--;
            }
        }
        return vector<int>(arr.begin() + left, arr.begin() + right + 1);
    }
};
