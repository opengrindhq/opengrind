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
        while (big >= 0) {
            if (count[big] == 0) {
                big--;
                continue;
            }
            // Write the largest letter that is left, up to the limit.
            int take = min(count[big], repeatLimit);
            out.append(take, char('a' + big));
            count[big] -= take;
            if (count[big] == 0) {
                big--;
                continue;
            }
            // Copies are left, so one smaller letter must break the run.
            int small = big - 1;
            while (small >= 0 && count[small] == 0) small--;
            if (small < 0) break;
            out.push_back(char('a' + small));
            count[small]--;
        }
        return out;
    }
};
