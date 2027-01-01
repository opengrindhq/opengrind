#include <string>
using namespace std;

class Solution {
public:
    long long countDivisibleByFive(string& s) {
        long long total = 0;
        for (int end = 0; end < (int)s.size(); end++) {
            char digit = s[end];
            int starts = end + 1; // a substring ending here can start at 0, 1, ..., end
            if (digit == '0' || digit == '5') total += starts;
        }
        return total;
    }
};
