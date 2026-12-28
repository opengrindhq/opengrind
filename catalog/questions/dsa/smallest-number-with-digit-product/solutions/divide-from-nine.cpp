#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestNumberWithDigitProduct(int n) {
        if (n == 1) return 1;
        vector<int> digits;
        for (int d = 9; d >= 2; d--) {
            while (n % d == 0) {
                digits.push_back(d);
                n /= d;
            }
        }
        if (n != 1) return 0;
        sort(digits.begin(), digits.end());
        long long value = 0;
        for (int digit : digits) {
            value = value * 10 + digit;
            if (value > INT_MAX) return 0;
        }
        return (int)value;
    }
};
