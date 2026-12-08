#include <cctype>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> spellchecker(vector<string>& wordlist, vector<string>& queries) {
        auto lowerOf = [](string s) {
            for (char& c : s) c = tolower(c);
            return s;
        };
        auto shapeOf = [](string s) {
            for (char& c : s) {
                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u') c = '*';
            }
            return s;
        };
        unordered_set<string> exact(wordlist.begin(), wordlist.end());
        unordered_map<string, string> byCase, byVowels;
        for (const string& word : wordlist) {
            string lower = lowerOf(word);
            byCase.emplace(lower, word);
            byVowels.emplace(shapeOf(lower), word);
        }
        vector<string> answer;
        for (const string& query : queries) {
            string lower = lowerOf(query);
            if (exact.count(query)) {
                answer.push_back(query);
            } else if (byCase.count(lower)) {
                answer.push_back(byCase[lower]);
            } else {
                auto it = byVowels.find(shapeOf(lower));
                if (it == byVowels.end()) {
                    answer.push_back("");
                } else {
                    answer.push_back(it->second);
                }
            }
        }
        return answer;
    }
};
