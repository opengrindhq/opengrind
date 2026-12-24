#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumProduct(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int n = values.size();
        int right = values[n - 1] * values[n - 2] * values[n - 3]; // the three largest
        int both = values[0] * values[1] * values[n - 1];          // the two smallest, possibly both negative, with the largest
        return max(right, both);
    }
};
