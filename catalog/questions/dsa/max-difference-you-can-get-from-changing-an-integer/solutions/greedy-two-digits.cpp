#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDiff(int num) {
        string s = to_string(num);
        string high = s, low = s;
        // Largest: the first digit that is not 9 becomes 9, everywhere it appears.
        for (size_t i = 0; i < s.size(); i++) {
            char up = s[i];
            if (up != '9') {
                replace(high.begin(), high.end(), up, '9');
                break;
            }
        }
        // Smallest: a leading digit that is not 1 becomes 1; otherwise the first digit that is neither 0 nor 1 becomes 0.
        for (size_t j = 0; j < s.size(); j++) {
            char down = s[j];
            if (j == 0 && down != '1') {
                replace(low.begin(), low.end(), down, '1');
                break;
            }
            if (down != '0' && down != '1') {
                replace(low.begin(), low.end(), down, '0');
                break;
            }
        }
        int gap = stoi(high) - stoi(low);
        return gap;
    }
};
