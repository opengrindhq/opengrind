#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int findSubstringInWraparoundString(string s) {
        // best[c]: the longest valid run that ends with letter c, over everything read so far.
        vector<int> best(26, 0);
        int run = 0;
        int previous = -1;
        for (int i = 0; i < (int)s.size(); i++) {
            int letter = s[i] - 'a';
            if (previous >= 0 && (letter - previous + 26) % 26 == 1) {
                run++;
            } else {
                run = 1;
            }
            int known = best[letter];
            best[letter] = max(known, run);
            previous = letter;
        }
        int total = 0;
        for (int b : best) {
            total += b;
        }
        return total;
    }
};
