#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string divideTruncated(int x, int y, int n) {
        const long long BASE = 1000000000;
        long long a = llabs((long long)x), b = llabs((long long)y);
        long long whole = a / b;
        // The number outgrows every built-in type, so keep it in blocks of nine digits, lowest block first.
        vector<long long> scaled = {a};
        string digits;
        for (int i = 0; i < n; i++) {
            long long carry = 0;
            for (long long& block : scaled) {
                long long grown = block * 10 + carry;
                block = grown % BASE;
                carry = grown / BASE;
            }
            if (carry > 0) scaled.push_back(carry);
            // Divide from the highest block down. Only the lowest block of the result holds the new digit.
            long long fits = 0, left = 0;
            for (int j = (int)scaled.size() - 1; j >= 0; j--) {
                long long part = left * BASE + scaled[j];
                fits = part / b;
                left = part % b;
            }
            long long digit = fits % 10;
            digits += char('0' + digit);
        }
        bool isZero = whole == 0 && digits.find_first_not_of('0') == string::npos;
        string sign = ((x < 0) != (y < 0) && !isZero) ? "-" : "";
        return sign + to_string(whole) + "." + digits;
    }
};
