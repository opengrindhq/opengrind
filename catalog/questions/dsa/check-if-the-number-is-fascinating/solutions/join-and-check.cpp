#include <set>
#include <string>
using namespace std;

class Solution {
public:
    bool isFascinating(int n) {
        int doubled = 2 * n;
        int tripled = 3 * n;
        string joined = to_string(n) + to_string(doubled) + to_string(tripled);
        if (joined.size() != 9) {
            return false;
        }
        set<char> seen;
        for (char digit : joined) {
            if (digit == '0' || seen.count(digit) > 0) {
                return false;
            }
            seen.insert(digit);
        }
        return true;
    }
};
