#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> addToArrayForm(vector<int>& num, int k) {
        vector<int> written;  // digits of the answer, ones first
        int carry = k;
        for (int i = (int)num.size() - 1; i >= 0; i--) {
            int digit = num[i];
            int total = carry + digit;
            written.push_back(total % 10);
            carry = total / 10;
        }
        while (carry > 0) {
            int total = carry;  // num has no digit here
            written.push_back(total % 10);
            carry = total / 10;
        }
        reverse(written.begin(), written.end());
        return written;
    }
};
