#include <set>
#include <string>
using namespace std;

class Solution {
public:
    bool isFascinating(int n) {
        string joined = "";
        for (int times = 1; times <= 3; times++) {
            int multiple = times * n;
            joined += to_string(multiple);
        }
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
