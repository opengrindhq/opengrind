#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    void duplicateZeros(vector<int>& arr) {
        int n = arr.size();
        int zeros = count(arr.begin(), arr.end(), 0);
        // The final layout has n + zeros slots. Fill it from the back, reading the original values.
        int src = n - 1, dst = n - 1 + zeros;
        while (src >= 0) {
            int value = arr[src];
            if (dst < n) arr[dst] = value;
            dst--;
            if (value == 0) {
                if (dst < n) arr[dst] = 0;
                dst--;
            }
            src--;
        }
    }
};
