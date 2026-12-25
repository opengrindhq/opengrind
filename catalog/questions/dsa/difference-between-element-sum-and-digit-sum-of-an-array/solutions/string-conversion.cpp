#include <cstdlib>
#include <string>
#include <vector>

using namespace std;

class Solution {
public:
    int differenceOfSum(vector<int>& nums) {
        int elem_sum = 0;
        for (int x : nums) elem_sum += x;
        int digit_sum = 0;
        for (int x : nums) {
            string digits = to_string(x);
            for (char ch : digits) {
                digit_sum += ch - '0';
            }
        }
        return abs(elem_sum - digit_sum);
    }
};
