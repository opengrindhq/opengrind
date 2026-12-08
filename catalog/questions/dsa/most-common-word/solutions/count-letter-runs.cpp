#include <cctype>
#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string mostCommonWord(string paragraph, vector<string>& banned) {
        set<string> bannedSet(banned.begin(), banned.end());
        map<string, int> counts;
        string word;
        paragraph += ' ';
        for (size_t i = 0; i < paragraph.size(); i++) {
            char ch = (char)tolower((unsigned char)paragraph[i]);
            if (ch >= 'a' && ch <= 'z') {
                word += ch;
            } else if (!word.empty()) {
                if (bannedSet.count(word) == 0) counts[word]++;
                word.clear();
            }
        }
        string best;
        int bestCount = 0;
        for (map<string, int>::iterator it = counts.begin(); it != counts.end(); ++it) {
            if (it->second > bestCount) {
                best = it->first;
                bestCount = it->second;
            }
        }
        return best;
    }
};
