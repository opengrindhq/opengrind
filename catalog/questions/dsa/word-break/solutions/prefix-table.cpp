#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool wordBreak(string s, vector<string>& wordDict) {
        unordered_set<string> words(wordDict.begin(), wordDict.end());
        size_t longest = 0;  // no piece longer than this can be a word
        for (const string& word : wordDict) {
            longest = max(longest, word.size());
        }
        vector<bool> can(s.size() + 1, false);  // can[i]: the first i letters can be cut into words
        can[0] = true;  // no letters at all need no cut
        for (size_t end = 1; end <= s.size(); end++) {
            for (size_t length = 1; length <= min(longest, end); length++) {
                size_t start = end - length;  // the last piece is s[start:end]
                string piece = s.substr(start, length);
                if (can[start] && words.count(piece)) {
                    can[end] = true;
                    break;
                }
            }
        }
        return can[s.size()];
    }
};
