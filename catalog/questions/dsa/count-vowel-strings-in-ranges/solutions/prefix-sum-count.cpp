#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> vowelStrings(vector<string>& words, vector<vector<int>>& queries) {
        auto isVowel = [](char c) {
            return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
        };
        // running[i] is how many of the words before index i count.
        vector<int> running(words.size() + 1, 0);
        for (size_t i = 0; i < words.size(); i++) {
            char first = words[i].front();
            char last = words[i].back();
            int adds = isVowel(first) && isVowel(last) ? 1 : 0;
            running[i + 1] = running[i] + adds;
        }
        vector<int> answers;
        answers.reserve(queries.size());
        for (const auto& query : queries) {
            int l = query[0], r = query[1];
            int upToR = running[r + 1];
            int beforeL = running[l];
            answers.push_back(upToR - beforeL);
        }
        return answers;
    }
};
