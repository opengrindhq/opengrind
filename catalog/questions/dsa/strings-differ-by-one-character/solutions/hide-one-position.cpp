#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasOneCharDifference(vector<string>& strings) {
        unordered_set<string> unique(strings.begin(), strings.end());
        unordered_set<string> seen;
        for (const string& word : unique) {
            for (size_t i = 0; i < word.size(); i++) {
                string hidden = word.substr(0, i) + "*" + word.substr(i + 1);
                if (seen.count(hidden)) return true;
                seen.insert(hidden);
            }
        }
        return false;
    }
};
