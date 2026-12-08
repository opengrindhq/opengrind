#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeMax(vector<int>& nums, int p) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int low = 0, high = values.back() - values.front();
        while (low < high) {
            int middle = low + (high - low) / 2;
            int pairs = 0;
            size_t i = 0;
            while (i + 1 < values.size()) {
                if (values[i + 1] - values[i] <= middle) {
                    pairs++;
                    i += 2;
                } else {
                    i++;
                }
            }
            if (pairs >= p) {
                high = middle;
            } else {
                low = middle + 1;
            }
        }
        return low;
    }
};
