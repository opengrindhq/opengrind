#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string repeatLimitedString(string s, int repeatLimit) {
        int count[26] = {0};
        for (char ch : s) count[ch - 'a']++;
        string out;
        int big = 25;
        int last = -1;  // the letter just written, none so far
        while (big >= 0) {
            if (count[big] == 0) {
                big--;
                continue;
            }
            // Write the largest letter that is left, up to the limit.
            int take = min(count[big], repeatLimit);
            out.append(take, char('a' + big));
            count[big] -= take;
            last = big;
            if (count[big] == 0) {
                big--;
                continue;
            }
            // Copies are left, so the largest other letter goes in between as a break letter.
            int small = big - 1;
            while (small >= 0 && count[small] == 0) small--;
            if (small < 0) break;
            out.push_back(char('a' + small));
            count[small]--;
            last = small;
        }
        return out;
    }
};
