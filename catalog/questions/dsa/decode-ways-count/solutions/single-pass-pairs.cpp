#include <string>
using namespace std;

class Solution {
public:
    int countCommandUnits(string s) {
        int total = (int)s.size();
        for (size_t i = 0; i + 1 < s.size(); i++) {
            int pair = (s[i] - '0') * 10 + (s[i + 1] - '0');
            if (pair <= 26) total++;
        }
        return total;
    }
};
