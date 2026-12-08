#include <set>
#include <string>
using namespace std;

class Solution {
public:
    bool isFascinating(int n) {
        string joined = to_string(n) + to_string(2 * n) + to_string(3 * n);
        if (joined.size() != 9 || joined.find('0') != string::npos) {
            return false;
        }
        set<char> digits(joined.begin(), joined.end());
        return digits.size() == 9;
    }
};
