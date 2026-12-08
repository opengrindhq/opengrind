#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasOneCharDifference(vector<string>& strings) {
        unordered_set<string> unique(strings.begin(), strings.end());
        unordered_set<string> seen;
        for (const string& s : unique) {
            for (size_t i = 0; i < s.size(); i++) {
                string key = to_string(i) + ":" + s.substr(0, i) + "*" + s.substr(i + 1);
                if (seen.count(key)) return true;
                seen.insert(key);
            }
        }
        return false;
    }
};
