#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool wordBreak(string s, vector<string>& wordDict) {
        return canSplit(s, wordDict, 0);
    }

private:
    // Can the letters from start to the end be cut into words?
    bool canSplit(const string& s, const vector<string>& wordDict, size_t start) {
        if (start == s.size()) {
            return true;  // nothing is left: the cut is finished
        }
        for (const string& word : wordDict) {
            if (s.compare(start, word.size(), word) == 0 && canSplit(s, wordDict, start + word.size())) {
                return true;
            }
        }
        return false;
    }
};
