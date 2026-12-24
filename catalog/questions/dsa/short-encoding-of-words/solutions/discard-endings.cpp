#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumLengthEncoding(vector<string>& words) {
        unordered_set<string> alive(words.begin(), words.end());
        for (const string& word : words) {
            // Every shorter ending of a word is already written inside it, so it needs no spot of its own.
            for (size_t start = 1; start < word.size(); start++) {
                string ending = word.substr(start);
                alive.erase(ending);
            }
        }
        int total = 0;
        for (const string& word : alive) {
            total += (int)word.size() + 1;
        }
        return total;
    }
};
