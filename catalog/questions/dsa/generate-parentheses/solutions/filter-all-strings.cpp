#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> generateParenthesis(int n) {
        vector<string> result;
        for (int mask = 0; mask < (1 << (2 * n)); mask++) {
            // Each bit of mask picks one character: 0 is an opening, 1 is a closing.
            string current;
            for (int i = 0; i < 2 * n; i++) {
                current.push_back(((mask >> i) & 1) == 0 ? '(' : ')');
            }
            int balance = 0; // openings read so far, minus closings
            bool valid = true;
            for (int at = 0; at < 2 * n; at++) {
                balance += current[at] == '(' ? 1 : -1;
                if (balance < 0) {
                    valid = false; // this closing has no opening before it
                    break;
                }
            }
            if (valid && balance == 0) result.push_back(current);
        }
        return result;
    }
};
