#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> wordBreak(string s, vector<string>& wordDict) {
        text = s;
        words = unordered_set<string>(wordDict.begin(), wordDict.end());
        results.clear();
        go(0, {});
        return results;
    }

private:
    string text;
    unordered_set<string> words;
    vector<string> results;

    // pieces is a copy for each call, so nothing has to be undone.
    void go(int start, vector<string> pieces) {
        if (start == (int)text.size()) {
            string sentence;
            for (size_t i = 0; i < pieces.size(); i++) {
                if (i > 0) sentence += " ";
                sentence += pieces[i];
            }
            results.push_back(sentence);
            return;
        }
        for (int end = start + 1; end <= (int)text.size(); end++) {
            string piece = text.substr(start, end - start);
            if (words.count(piece)) {
                vector<string> longer = pieces;
                longer.push_back(piece);
                go(end, longer);
            }
        }
    }
};
