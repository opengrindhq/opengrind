#include <cctype>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    string mostCommonWord(string paragraph, vector<string>& banned) {
        unordered_set<string> bannedSet(banned.begin(), banned.end());
        unordered_map<string, int> counts;
        string word;
        string text;
        for (char ch : paragraph) text += (char)tolower((unsigned char)ch);
        text += ' ';
        for (size_t i = 0; i < text.size(); i++) {
            char ch = text[i];
            if (ch >= 'a' && ch <= 'z') {
                word += ch;
            } else if (!word.empty()) {
                if (bannedSet.count(word) == 0) counts[word]++;
                word.clear();
            }
        }
        string best;
        int bestCount = 0;
        for (unordered_map<string, int>::iterator it = counts.begin(); it != counts.end(); ++it) {
            if (it->second > bestCount) {
                best = it->first;
                bestCount = it->second;
            }
        }
        return best;
    }
};
