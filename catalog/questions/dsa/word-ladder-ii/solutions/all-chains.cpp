#include <algorithm>
#include <climits>
#include <functional>
#include <string>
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
        vector<vector<string>> chains;
        vector<string> chain = {beginWord};
        unordered_set<string> onChain = {beginWord};
        function<void(const string&)> extend = [&](const string& word) {
            if (word == endWord) {
                chains.push_back(chain);
                return;
            }
            for (size_t i = 0; i < word.size(); i++) {
                for (char letter = 'a'; letter <= 'z'; letter++) {
                    string candidate = word;
                    candidate[i] = letter;
                    if (words.count(candidate) && !onChain.count(candidate)) {
                        onChain.insert(candidate);
                        chain.push_back(candidate);
                        extend(candidate);
                        chain.pop_back();
                        onChain.erase(candidate);
                    }
                }
            }
        };
        extend(beginWord);
        size_t shortest = INT_MAX;
        for (const auto& found : chains) {
            shortest = min(shortest, found.size());
        }
        for (const auto& found : chains) {
            if (found.size() == shortest) {
                result.push_back(found);
            }
        }
        return result;
    }
};
