#include <string>
using namespace std;

class Solution {
public:
    string sumPalindromes(int n) {
        int halfLength = (n + 1) / 2;
        int first = 1;
        for (int k = 1; k < halfLength; k++) first *= 10;
        int last = first * 10 - 1;
        if (n == 1) first = 0;
        long long total = 0;
        for (int half = first; half <= last; half++) {
            string left = to_string(half);
            // An odd length has one middle digit, already in left.
            string right = string(left.rbegin(), left.rend()).substr(n % 2);
            long long number = stoll(left + right);
            total += number;
        }
        return to_string(total);
    }
};
