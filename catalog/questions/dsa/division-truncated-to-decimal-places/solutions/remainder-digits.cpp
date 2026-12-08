#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    string divideTruncated(int x, int y, int n) {
        long long a = llabs((long long)x), b = llabs((long long)y);
        long long whole = a / b, rem = a % b;
        string digits;
        for (int i = 0; i < n; i++) {
            rem *= 10;
            digits += char('0' + rem / b);
            rem %= b;
        }
        bool isZero = whole == 0 && digits.find_first_not_of('0') == string::npos;
        string sign = ((x < 0) != (y < 0) && !isZero) ? "-" : "";
        return sign + to_string(whole) + "." + digits;
    }
};
