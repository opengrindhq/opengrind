#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortTransformedArray(vector<int>& nums, int a, int b, int c) {
        auto f = [&](int x) { return a * x * x + b * x + c; };
        int n = nums.size();
        vector<int> out(n);
        int left = 0, right = n - 1;
        int pos, step;
        if (a >= 0) {
            // A valley or a slope: nothing between the ends is above both, so place the largest result first, from the back.
            pos = n - 1;
            step = -1;
        } else {
            // A hill: nothing between the ends is below both, so place the smallest result first, from the front.
            pos = 0;
            step = 1;
        }
        while (left <= right) {
            int leftValue = f(nums[left]);
            int rightValue = f(nums[right]);
            bool takeLeft = a >= 0 ? leftValue >= rightValue : leftValue <= rightValue;
            int value;
            if (takeLeft) {
                value = leftValue;
                left++;
            } else {
                value = rightValue;
                right--;
            }
            out[pos] = value;
            pos += step;
        }
        return out;
    }
};
