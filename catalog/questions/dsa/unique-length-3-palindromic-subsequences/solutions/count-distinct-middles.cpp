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
            int start = first[letter], end = last[letter];
            unordered_set<char> middles;
            if (end - start >= 2) {
                // Each letter that can sit between the two ends counts once.
                for (int i = start + 1; i < end; i++) middles.insert(s[i]);
            }
            int count = (int)middles.size();
            total += count;
        }
        return total;
    }
};
