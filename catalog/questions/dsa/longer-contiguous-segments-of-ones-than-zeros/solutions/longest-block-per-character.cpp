#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    bool checkZeroOnes(string s) {
        int longest[2] = {0, 0};
        int run = 0;
        char prev = 0;
        for (char ch : s) {
            run = (ch == prev) ? run + 1 : 1;
            prev = ch;
            int k = ch - '0';
            longest[k] = max(longest[k], run);
        }
        return longest[1] > longest[0];
    }
};
