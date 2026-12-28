#include <cctype>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> spellchecker(vector<string>& wordlist, vector<string>& queries) {
        unordered_set<string> exact(wordlist.begin(), wordlist.end());
        unordered_map<string, string> byCase, byVowels;
        for (const string& word : wordlist) {
            string lower = lowerOf(word);
            string shape = shapeOf(lower);
            if (!byCase.count(lower)) byCase[lower] = word;
            if (!byVowels.count(shape)) byVowels[shape] = word;
        }
        vector<string> answer;
        for (const string& query : queries) {
            string queryLower = lowerOf(query);
            string queryShape = shapeOf(queryLower);
            string pick = "";
            if (exact.count(query)) {
                pick = query;
            } else if (byCase.count(queryLower)) {
                pick = byCase[queryLower];
            } else if (byVowels.count(queryShape)) {
                pick = byVowels[queryShape];
            }
            answer.push_back(pick);
        }
        return answer;
    }

private:
    string lowerOf(string word) {
        for (char& c : word) c = tolower(c);
        return word;
    }

    string shapeOf(string lower) {
        for (char& c : lower) {
            if (string("aeiou").find(c) != string::npos) c = '*';
        }
        return lower;
    }
};
