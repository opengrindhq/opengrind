#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    string longestWord(vector<string>& words) {
        vector<string> sorted = words;
        sort(sorted.begin(), sorted.end());
        unordered_set<string> buildable;
        string best;
        for (const string& word : sorted) {
            if (word.size() == 1 || buildable.count(word.substr(0, word.size() - 1))) {
                buildable.insert(word);
                if (word.size() > best.size()) best = word;
            }
        }
        return best;
    }
};
