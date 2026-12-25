#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPrefixes(vector<string>& words, string s) {
        int count = 0;
        for (int i = 0; i < (int)words.size(); i++) {
            const string& word = words[i];
            // A longer word is never a prefix. Otherwise every letter of word must agree with the front of s.
            if (word.size() <= s.size() && s.compare(0, word.size(), word) == 0) {
                count++;
            }
        }
        return count;
    }
};
