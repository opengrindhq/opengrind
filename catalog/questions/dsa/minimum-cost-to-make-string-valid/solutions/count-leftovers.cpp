#include <string>
using namespace std;

class Solution {
public:
    int minCostToMakeValid(string s) {
        if (s.size() % 2 == 1) return -1;
        int openers = 0, closers = 0;
        for (char c : s) {
            if (c == '{') openers++;
            else if (openers > 0) openers--;
            else closers++;
        }
        int closerFlips = (closers + 1) / 2;
        int openerFlips = (openers + 1) / 2;
        return closerFlips + openerFlips;
    }
};
