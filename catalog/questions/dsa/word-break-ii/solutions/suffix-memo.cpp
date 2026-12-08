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
        vector<string> out;
        for (const auto& pieces : fromIndex(0)) {
            string sentence;
            for (size_t i = 0; i < pieces.size(); i++) {
                if (i > 0) sentence += " ";
                sentence += pieces[i];
            }
            out.push_back(sentence);
        }
        return out;
    }

private:
    string text;
    unordered_set<string> words;
    unordered_map<int, vector<vector<string>>> memo;

    // Every way to cut the rest of the text from this position, each as a list of pieces.
    const vector<vector<string>>& fromIndex(int start) {
        auto hit = memo.find(start);
        if (hit != memo.end()) return hit->second;
        vector<vector<string>> found;
        if (start == (int)text.size()) {
            found.push_back({});
        } else {
            for (int end = start + 1; end <= (int)text.size(); end++) {
                string piece = text.substr(start, end - start);
                if (words.count(piece)) {
                    for (const auto& rest : fromIndex(end)) {
                        vector<string> sentence = {piece};
                        sentence.insert(sentence.end(), rest.begin(), rest.end());
                        found.push_back(sentence);
                    }
                }
            }
        }
        memo[start] = found;
        return memo[start];
    }
};
