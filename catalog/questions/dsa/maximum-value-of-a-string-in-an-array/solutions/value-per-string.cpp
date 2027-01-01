#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumValue(vector<string>& strs) {
        int best = 0;
        for (const string& s : strs) {
            int value = 0;
            for (char c : s) {
                if (c < '0' || c > '9') {
                    value = (int)s.size(); // a letter: the length rule, whatever came before
                    break;
                }
                value = value * 10 + (c - '0');
            }
            best = max(best, value);
        }
        return best;
    }
};
