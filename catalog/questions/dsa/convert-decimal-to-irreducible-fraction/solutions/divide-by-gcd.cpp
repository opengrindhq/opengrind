#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> convertDecimal(string integerPart, string fractionalPart) {
        long long num = stoll(integerPart) * 100000000LL + stoll(fractionalPart);
        long long den = 100000000LL;
        long long g = gcd(num, den);
        return {num / g, den / g};
    }
};
