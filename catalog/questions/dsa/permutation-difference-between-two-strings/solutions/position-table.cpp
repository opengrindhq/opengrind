#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int findPermutationDifference(string s, string t) {
        int position[26] = {};
        for (int k = 0; k < (int)t.size(); k++) {
            char letter = t[k];
            position[letter - 'a'] = k;
        }
        int total = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            int j = position[s[i] - 'a'];
            int gap = abs(i - j);
            total += gap;
        }
        return total;
    }
};
