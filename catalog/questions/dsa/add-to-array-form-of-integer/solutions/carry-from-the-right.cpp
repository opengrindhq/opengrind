#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> addToArrayForm(vector<int>& num, int k) {
        vector<int> result;
        int carry = k;
        for (int i = (int)num.size() - 1; i >= 0; i--) {
            carry += num[i];
            result.push_back(carry % 10);
            carry /= 10;
        }
        while (carry > 0) {
            result.push_back(carry % 10);
            carry /= 10;
        }
        reverse(result.begin(), result.end());
        return result;
    }
};
