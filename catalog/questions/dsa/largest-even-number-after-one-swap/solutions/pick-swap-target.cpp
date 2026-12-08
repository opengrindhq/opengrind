#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string largestEvenAfterSwap(string s) {
        int n = s.size();
        int last = s[n - 1] - '0';
        int target = -1;
        for (int i = 0; i < n - 1 && target < 0; i++) {
            int digit = s[i] - '0';
            if (digit % 2 == 0 && digit < last) target = i;
        }
        for (int i = n - 2; target < 0 && i >= 0; i--) {
            if ((s[i] - '0') % 2 == 0) target = i;
        }
        if (target < 0) return "-1";
        swap(s[target], s[n - 1]);
        return s;
    }
};
