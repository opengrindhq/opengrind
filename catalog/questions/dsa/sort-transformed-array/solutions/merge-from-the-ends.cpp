#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortTransformedArray(vector<int>& nums, int a, int b, int c) {
        int n = nums.size();
        vector<int> out(n);
        int left = 0, right = n - 1;
        if (a >= 0) {
            // The curve rises away from its turn, so the largest unplaced result is at an end. Fill from the back.
            int pos = n - 1;
            while (left <= right) {
                int fl = a * nums[left] * nums[left] + b * nums[left] + c;
                int fr = a * nums[right] * nums[right] + b * nums[right] + c;
                if (fl >= fr) {
                    out[pos--] = fl;
                    left++;
                } else {
                    out[pos--] = fr;
                    right--;
                }
            }
        } else {
            // The curve falls away from its turn, so the smallest unplaced result is at an end. Fill from the front.
            int pos = 0;
            while (left <= right) {
                int fl = a * nums[left] * nums[left] + b * nums[left] + c;
                int fr = a * nums[right] * nums[right] + b * nums[right] + c;
                if (fl <= fr) {
                    out[pos++] = fl;
                    left++;
                } else {
                    out[pos++] = fr;
                    right--;
                }
            }
        }
        return out;
    }
};
