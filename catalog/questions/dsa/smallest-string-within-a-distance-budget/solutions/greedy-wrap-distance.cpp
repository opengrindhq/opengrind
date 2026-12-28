#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string getSmallestString(string s, int k) {
        string out;
        for (char ch : s) {
            int down = ch - 'a';  // steps to 'a' back through the alphabet
            int up = 26 - down;   // steps to 'a' forward, past 'z'
            int cost = min(down, up);
            if (cost <= k) {
                out += 'a';
                k -= cost;
            } else {
                // 'a' is out of reach both ways, so go back by all the budget left.
                int lowest = down - k;
                out += (char)('a' + lowest);
                k = 0;
            }
        }
        return out;
    }
};
