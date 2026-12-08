#include <cstdlib>
#include <numeric>
#include <regex>
#include <string>
using namespace std;

class Solution {
public:
    string fractionAddition(string expression) {
        long long num = 0, den = 1;
        regex term(R"(([+-]?)(\d+)/(\d+))");
        for (sregex_iterator it(expression.begin(), expression.end(), term), last; it != last; ++it) {
            long long n = stoll((*it)[2].str()) * ((*it)[1].str() == "-" ? -1 : 1);
            long long d = stoll((*it)[3].str());
            num = num * d + n * den;
            den *= d;
            long long g = gcd(llabs(num), den);
            num /= g;
            den /= g;
        }
        return to_string(num) + "/" + to_string(den);
    }
};
