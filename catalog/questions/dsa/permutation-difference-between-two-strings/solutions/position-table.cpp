#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int findPermutationDifference(string s, string t) {
        int position[26];
        for (int i = 0; i < (int)t.size(); i++) {
            position[t[i] - 'a'] = i;
        }
        int total = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            total += abs(i - position[s[i] - 'a']);
        }
        return total;
    }
};
