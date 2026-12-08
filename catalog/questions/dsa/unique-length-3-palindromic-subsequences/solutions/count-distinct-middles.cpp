#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countPalindromicSubsequence(string s) {
        vector<int> first(26, -1), last(26, -1);
        for (int i = 0; i < (int)s.size(); i++) {
            int letter = s[i] - 'a';
            if (first[letter] < 0) first[letter] = i;
            last[letter] = i;
        }
        int total = 0;
        for (int letter = 0; letter < 26; letter++) {
            if (first[letter] < 0 || last[letter] - first[letter] < 2) continue;
            // Each letter that can sit between the two ends counts once.
            unordered_set<char> middles(s.begin() + first[letter] + 1, s.begin() + last[letter]);
            total += (int)middles.size();
        }
        return total;
    }
};
