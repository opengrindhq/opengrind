#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumElementAfterDecrementingAndRearranging(vector<int>& arr) {
        vector<int> values = arr;
        sort(values.begin(), values.end());
        int top = 0;
        for (int x : values) {
            int limit = top + 1;
            top = min(x, limit);
        }
        return top;
    }
};
