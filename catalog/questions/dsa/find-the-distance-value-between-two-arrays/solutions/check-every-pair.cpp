#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int findTheDistanceValue(vector<int>& arr1, vector<int>& arr2, int d) {
        int count = 0;
        for (int x : arr1) {
            bool clear = true;
            for (int y : arr2) {
                int gap = abs(x - y);
                // One entry within d settles this value, so the rest need no measuring.
                if (gap <= d) {
                    clear = false;
                    break;
                }
            }
            if (clear) count++;
        }
        return count;
    }
};
