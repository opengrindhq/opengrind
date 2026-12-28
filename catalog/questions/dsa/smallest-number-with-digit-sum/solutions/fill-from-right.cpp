#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string smallestNumberWithDigitSum(int n, int k) {
        if (k < 1 || k > 9 * n) return "-1";
        string digits(n, '0');
        int most = 9 * (n - 1); // the most the digits after the first can add
        int first = max(1, k - most);
        digits[0] = '0' + first;
        int rem = k - first;
        for (int i = n - 1; i > 0; i--) {
            int d = min(9, rem);
            digits[i] = '0' + d;
            rem -= d;
        }
        return digits;
    }
};
