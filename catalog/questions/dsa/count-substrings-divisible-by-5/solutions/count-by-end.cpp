#include <string>
using namespace std;

class Solution {
public:
    long long countDivisibleByFive(string& s) {
        long long total = 0;
        for (int j = 0; j < (int)s.size(); j++) {
            if (s[j] == '0' || s[j] == '5') total += j + 1;
        }
        return total;
    }
};
