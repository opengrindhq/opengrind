#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumElementAfterDecrementingAndRearranging(vector<int>& arr) {
        vector<int> sorted_arr = arr;
        sort(sorted_arr.begin(), sorted_arr.end());
        int top = 0;
        for (int x : sorted_arr) {
            top = min(x, top + 1);
        }
        return top;
    }
};
