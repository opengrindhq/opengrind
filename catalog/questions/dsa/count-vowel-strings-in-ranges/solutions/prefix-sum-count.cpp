#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> vowelStrings(vector<string>& words, vector<vector<int>>& queries) {
        auto isVowel = [](char c) {
            return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
        };
        // running[i] counts the qualifying words among the first i words.
        vector<int> running(words.size() + 1, 0);
        for (size_t i = 0; i < words.size(); i++) {
            const string& word = words[i];
            bool counts = isVowel(word.front()) && isVowel(word.back());
            running[i + 1] = running[i] + (counts ? 1 : 0);
        }
        vector<int> answers;
        answers.reserve(queries.size());
        for (const auto& query : queries) {
            answers.push_back(running[query[1] + 1] - running[query[0]]);
        }
        return answers;
    }
};
