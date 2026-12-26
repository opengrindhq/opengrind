#include <cmath>
#include <cstdlib>
#include <vector>

using namespace std;

class Solution {
public:
    int differenceOfSum(vector<int>& nums) {
        int elem_sum = 0;
        int digit_sum = 0;
        for (int x : nums) {
            elem_sum += x;
            int val = x;
            while (val > 0) {
                int digit = val % 10;
                digit_sum += digit;
                val /= 10;
            }
        }
        return abs(elem_sum - digit_sum);
    }
};
