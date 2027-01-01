#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int findPermutationDifference(string s, string t) {
        int total = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            char ch = s[i];
            for (int j = 0; j < (int)t.size(); j++) {
                if (t[j] == ch) {
                    int gap = abs(i - j);
                    total += gap;
                    break;
                }
            }
        }
        return total;
    }
};
