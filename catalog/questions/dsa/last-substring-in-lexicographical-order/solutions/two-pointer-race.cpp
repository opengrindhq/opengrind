#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string lastSubstring(string s) {
        int n = s.size();
        // i is the best start so far, j is the challenger, and k is how many letters from them have matched.
        int i = 0, j = 1, k = 0;
        while (j + k < n) {
            char a = s[i + k], b = s[j + k];
            if (a == b) {
                k++;
                continue;
            }
            if (a < b) {
                i = max(i + k + 1, j);
            } else {
                j = j + k + 1;
            }
            if (i == j) j++;
            k = 0;
        }
        return s.substr(i);
    }
};
