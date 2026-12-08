#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numDupDigitsAtMostN(int n) {
        string digits = to_string(n);
        int length = digits.size();
        long long unique = 0;
        for (int size = 1; size < length; size++) {
            unique += 9 * perm(9, size - 1);
        }
        vector<bool> used(10, false);
        bool complete = true;
        for (int i = 0; i < length; i++) {
            int digit = digits[i] - '0';
            int low = (i == 0) ? 1 : 0;
            for (int c = low; c < digit; c++) {
                if (!used[c]) unique += perm(9 - i, length - i - 1);
            }
            if (used[digit]) {
                complete = false;
                break;
            }
            used[digit] = true;
        }
        if (complete) unique += 1;
        return n - (int)unique;
    }

private:
    // Ways to fill b slots from a distinct digits, in order.
    long long perm(int a, int b) {
        long long result = 1;
        for (int t = 0; t < b; t++) result *= (a - t);
        return result;
    }
};
