#include <string>
using namespace std;

class Solution {
public:
    bool canSplit(string s) {
        int counts[26] = {0};
        for (char ch : s) {
            if (++counts[ch - 'a'] >= 3) return true;
        }
        return false;
    }
};
