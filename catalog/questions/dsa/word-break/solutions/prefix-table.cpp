#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool wordBreak(string s, vector<string>& wordDict) {
        unordered_set<string> words(wordDict.begin(), wordDict.end());
        size_t longest = 0;
        for (const string& word : wordDict) {
            longest = max(longest, word.size());
        }
        vector<bool> can(s.size() + 1, false);
        can[0] = true;
        for (size_t end = 1; end <= s.size(); end++) {
            for (size_t length = 1; length <= min(longest, end); length++) {
                if (can[end - length] && words.count(s.substr(end - length, length))) {
                    can[end] = true;
                    break;
                }
            }
        }
        return can[s.size()];
    }
};
