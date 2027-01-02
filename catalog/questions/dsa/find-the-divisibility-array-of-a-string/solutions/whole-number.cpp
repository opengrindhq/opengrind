#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> divisibilityArray(string word, int m) {
        // C++ has no built-in big number, so the value is kept in parts of nine digits, lowest part first.
        const long long BASE = 1000000000;
        vector<int> result;
        vector<long long> value(1, 0);
        for (char ch : word) {
            int digit = ch - '0';
            // value = value * 10 + digit
            long long carry = digit;
            for (size_t part = 0; part < value.size(); part++) {
                long long grown = value[part] * 10 + carry;
                value[part] = grown % BASE;
                carry = grown / BASE;
            }
            if (carry > 0) value.push_back(carry);
            // remainder = value % m, by ordinary long division from the highest part down
            long long remainder = 0;
            for (size_t part = value.size(); part-- > 0;) {
                remainder = (remainder * BASE + value[part]) % m;
            }
            result.push_back(remainder == 0 ? 1 : 0);
        }
        return result;
    }
};
