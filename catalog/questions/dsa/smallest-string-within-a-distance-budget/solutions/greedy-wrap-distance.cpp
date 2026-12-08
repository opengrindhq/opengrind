#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string getSmallestString(string s, int k) {
        for (char& ch : s) {
            int c = ch - 'a';
            // The cheaper way to reach 'a' from this letter, going round the loop the shorter way.
            int cost = min(c, 26 - c);
            if (cost <= k) {
                ch = 'a';
                k -= cost;
            } else {
                // Too dear to reach 'a', so move down the alphabet by all the budget left.
                ch = (char)('a' + c - k);
                k = 0;
            }
        }
        return s;
    }
};
