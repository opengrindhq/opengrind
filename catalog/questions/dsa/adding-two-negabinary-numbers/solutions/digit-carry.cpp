#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> addNegabinary(vector<int>& arr1, vector<int>& arr2) {
        int i = arr1.size() - 1, j = arr2.size() - 1, carry = 0;
        vector<int> digits;
        while (i >= 0 || j >= 0 || carry != 0) {
            int total = carry;
            if (i >= 0) total += arr1[i--];
            if (j >= 0) total += arr2[j--];
            int digit = ((total % 2) + 2) % 2;
            digits.push_back(digit);
            carry = -((total - digit) / 2);
        }
        while (digits.size() > 1 && digits.back() == 0) digits.pop_back();
        reverse(digits.begin(), digits.end());
        return digits;
    }
};
