#include <cstdlib>
#include <numeric>
#include <regex>
#include <string>
using namespace std;

class Solution {
public:
    string fractionAddition(string expression) {
        long long totalTop = 0, totalBottom = 1;
        regex term(R"(([+-]?)(\d+)/(\d+))");
        for (sregex_iterator it(expression.begin(), expression.end(), term), last; it != last; ++it) {
            long long n = stoll((*it)[2].str()) * ((*it)[1].str() == "-" ? -1 : 1);
            long long d = stoll((*it)[3].str());
            // The sum over one shared bottom, before it is reduced.
            long long sumTop = totalTop * d + n * totalBottom;
            long long sumBottom = totalBottom * d;
            long long g = gcd(llabs(sumTop), sumBottom);
            totalTop = sumTop / g;
            totalBottom = sumBottom / g;
        }
        return to_string(totalTop) + "/" + to_string(totalBottom);
    }
};
