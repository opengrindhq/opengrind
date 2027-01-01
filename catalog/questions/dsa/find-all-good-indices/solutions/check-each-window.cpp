#include <vector>
using namespace std;

class Solution {
public:
    vector<int> goodIndices(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> out;
        for (int i = k; i < n - k; i++) {
            // The k values before i: no value may be higher than the one before it.
            bool leftOk = true;
            for (int p = i - k + 1; p < i; p++) {
                if (nums[p - 1] < nums[p]) {
                    leftOk = false;
                    break;
                }
            }
            // The k values after i: no value may be lower than the one before it.
            bool rightOk = true;
            for (int q = i + 2; q <= i + k; q++) {
                if (nums[q - 1] > nums[q]) {
                    rightOk = false;
                    break;
                }
            }
            if (leftOk && rightOk) out.push_back(i);
        }
        return out;
    }
};
