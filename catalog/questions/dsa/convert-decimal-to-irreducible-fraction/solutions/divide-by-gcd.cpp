#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> convertDecimal(string integerPart, string fractionalPart) {
        long long top = stoll(integerPart) * 100000000LL + stoll(fractionalPart);
        long long bottom = 100000000LL;
        long long factor = gcd(top, bottom);
        return {top / factor, bottom / factor};
    }
};
