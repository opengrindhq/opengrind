#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortTransformedArray(vector<int>& nums, int a, int b, int c) {
        // Not the optimal answer: the results are sorted from scratch, though the input is already in order.
        vector<int> results;
        for (int x : nums) {
            int value = a * x * x + b * x + c;
            results.push_back(value);
        }
        vector<int> out = results;
        sort(out.begin(), out.end());
        return out;
    }
};
