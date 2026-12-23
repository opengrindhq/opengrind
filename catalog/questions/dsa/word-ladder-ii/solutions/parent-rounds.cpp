#include <functional>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> findLadders(string beginWord, string endWord, vector<string>& wordList) {
        unordered_set<string> words(wordList.begin(), wordList.end());
        vector<vector<string>> result;
        if (!words.count(endWord)) {
            return result;
        }
        unordered_map<string, vector<string>> parents;
        unordered_set<string> seen = {beginWord};
        vector<string> level = {beginWord};
        while (!level.empty() && !parents.count(endWord)) {
            unordered_map<string, vector<string>> found;
            for (const string& word : level) {
                vector<string> reached;
                for (size_t i = 0; i < word.size(); i++) {
                    for (char letter = 'a'; letter <= 'z'; letter++) {
                        string candidate = word;
                        candidate[i] = letter;
                        if (words.count(candidate) && !seen.count(candidate)) {
                            reached.push_back(candidate);
                            found[candidate].push_back(word);
                        }
                    }
                }
            }
            level.clear();
            for (const auto& entry : found) {
                seen.insert(entry.first);
                parents[entry.first] = entry.second;
                level.push_back(entry.first);
            }
        }
        if (!parents.count(endWord)) {
            return result;
        }
        vector<string> backward = {endWord};
        function<void(const string&)> walk = [&](const string& word) {
            if (word == beginWord) {
                result.push_back(vector<string>(backward.rbegin(), backward.rend()));
                return;
            }
            for (const string& parent : parents[word]) {
                backward.push_back(parent);
                walk(parent);
                backward.pop_back();
            }
        };
        walk(endWord);
        return result;
    }
};
