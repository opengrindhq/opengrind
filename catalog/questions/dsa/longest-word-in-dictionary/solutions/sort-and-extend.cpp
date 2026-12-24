#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    string longestWord(vector<string>& words) {
        vector<string> ordered = words;
        sort(ordered.begin(), ordered.end());  // every prefix now comes before the words that extend it
        unordered_set<string> buildable;
        string best;
        for (const string& word : ordered) {
            string shorter = word.substr(0, word.size() - 1);
            if (word.size() == 1 || buildable.count(shorter)) {
                buildable.insert(word);
                if (word.size() > best.size()) best = word;
            }
        }
        return best;
    }
};
