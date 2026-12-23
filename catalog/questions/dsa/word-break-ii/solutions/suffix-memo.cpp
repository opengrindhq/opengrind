#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> wordBreak(string s, vector<string>& wordDict) {
        text = s;
        words = unordered_set<string>(wordDict.begin(), wordDict.end());
        memo.clear();
        vector<string> sentences;
        for (const auto& pieces : waysFrom(0)) {
            string sentence;
            for (size_t i = 0; i < pieces.size(); i++) {
                if (i > 0) sentence += " ";
                sentence += pieces[i];
            }
            sentences.push_back(sentence);
        }
        return sentences;
    }

private:
    string text;
    unordered_set<string> words;
    unordered_map<int, vector<vector<string>>> memo;
    const vector<vector<string>> atEnd = {{}};  // nothing left: one way, with no pieces

    // Every way to cut the letters from start to the end, each as a list of pieces.
    const vector<vector<string>>& waysFrom(int start) {
        if (start == (int)text.size()) return atEnd;
        if (!memo.count(start)) {
            vector<vector<string>> found;
            for (int end = start + 1; end <= (int)text.size(); end++) {
                string piece = text.substr(start, end - start);
                if (words.count(piece)) {
                    const auto& rests = waysFrom(end);
                    vector<vector<string>> joined;
                    for (const auto& rest : rests) {
                        vector<string> way = {piece};
                        way.insert(way.end(), rest.begin(), rest.end());
                        joined.push_back(way);
                    }
                    found.insert(found.end(), joined.begin(), joined.end());
                }
            }
            memo[start] = found;
        }
        return memo[start];
    }
};
