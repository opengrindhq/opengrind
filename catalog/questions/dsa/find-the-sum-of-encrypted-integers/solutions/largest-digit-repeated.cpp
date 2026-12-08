#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfEncryptedInt(vector<int>& nums) {
        int total = 0;
        for (int x : nums) {
            string digits = to_string(x);
            int largest = 0;
            for (char c : digits) {
                largest = max(largest, c - '0');
            }
            int ones = 0;
            for (size_t i = 0; i < digits.size(); i++) {
                ones = ones * 10 + 1;
            }
            total += largest * ones;
        }
        return total;
    }
};
