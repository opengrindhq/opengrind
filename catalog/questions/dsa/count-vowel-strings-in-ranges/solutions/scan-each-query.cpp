#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> vowelStrings(vector<string>& words, vector<vector<int>>& queries) {
        auto isVowel = [](char c) {
            return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
        };
        vector<int> answers;
        answers.reserve(queries.size());
        for (const auto& query : queries) {
            int l = query[0], r = query[1];
            int total = 0;
            for (int i = l; i <= r; i++) {
                char first = words[i].front();
                char last = words[i].back();
                bool counts = isVowel(first) && isVowel(last);
                if (counts) total++;
            }
            answers.push_back(total);
        }
        return answers;
    }
};
