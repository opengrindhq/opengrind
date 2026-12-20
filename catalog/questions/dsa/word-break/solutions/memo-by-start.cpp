#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool wordBreak(string s, vector<string>& wordDict) {
        known.clear();
        return canSplit(s, wordDict, 0);
    }

private:
    unordered_map<size_t, bool> known;  // start -> can the letters from start to the end be cut? False answers are kept too

    bool canSplit(const string& s, const vector<string>& wordDict, size_t start) {
        if (start == s.size()) {
            return true;  // nothing is left: the cut is finished
        }
        if (!known.count(start)) {
            bool found = false;
            for (const string& word : wordDict) {
                if (s.compare(start, word.size(), word) == 0 && canSplit(s, wordDict, start + word.size())) {
                    found = true;
                    break;
                }
            }
            known[start] = found;
        }
        return known[start];
    }
};
