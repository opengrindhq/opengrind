#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestSortedSubstring(string s) {
        int zeros = 0;  // longest run that ends here in a 0, so all of it is 0s
        int ones = 0;   // longest run that ends here in a 1
        int best = 0;
        for (size_t i = 0; i < s.size(); i += 2) {
            char a = s[i], b = s[i + 1];
            if (a != b) {
                int inside = max(zeros, ones) + 1;  // use it as 10 and stop after the 1
                best = max(best, inside);
                ones = zeros + 2;
                zeros = 1;
            } else if (a == '0') {
                zeros += 2;
                ones = 0;
            } else {
                ones = max(zeros, ones) + 2;
                zeros = 0;
            }
            best = max(best, max(zeros, ones));
        }
        return best;
    }
};
