#include <string>
using namespace std;

class Solution {
public:
    bool rotateString(string s, string goal) {
        int n = s.size();
        if ((int)goal.size() != n) return false;
        for (int k = 0; k < n; k++) {
            // Shift k: the first k letters have moved behind the rest.
            string front = s.substr(0, k);
            string rest = s.substr(k);
            string shift = rest + front;
            if (shift == goal) return true;
        }
        return false;
    }
};
