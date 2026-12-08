#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int rearrangeCharacters(string s, string target) {
        vector<int> supply(26, 0), need(26, 0);
        for (char ch : s) supply[ch - 'a']++;
        for (char ch : target) need[ch - 'a']++;
        int best = (int)s.size();
        for (int i = 0; i < 26; i++) {
            if (need[i] > 0) best = min(best, supply[i] / need[i]);
        }
        return best;
    }
};
