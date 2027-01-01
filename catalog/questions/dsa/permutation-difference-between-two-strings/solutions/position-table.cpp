#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int findPermutationDifference(string s, string t) {
        int position[26] = {};
        for (int j = 0; j < (int)t.size(); j++) {
            position[t[j] - 'a'] = j;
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
