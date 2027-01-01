#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    string divideTruncated(int x, int y, int n) {
        long long a = llabs((long long)x), b = llabs((long long)y);
        long long whole = a / b, first = a % b;
        long long rem = first;
        string digits;
        for (int i = 0; i < n; i++) {
            long long tens = rem * 10;
            long long digit = tens / b;
            long long used = digit * b;
            rem = tens - used;
            digits += char('0' + digit);
        }
        bool isZero = whole == 0 && digits.find_first_not_of('0') == string::npos;
        string sign = ((x < 0) != (y < 0) && !isZero) ? "-" : "";
        return sign + to_string(whole) + "." + digits;
    }
};
