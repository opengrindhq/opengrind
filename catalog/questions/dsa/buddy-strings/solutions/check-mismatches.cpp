#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool buddyStrings(string s, string goal) {
        if (s.size() != goal.size()) return false;
        vector<size_t> diff;
        for (size_t i = 0; i < s.size(); i++) {
            if (s[i] != goal[i]) {
                diff.push_back(i);
                if (diff.size() > 2) return false;
            }
        }
        if (diff.empty()) {
            vector<bool> seen(256, false);
            for (char ch : s) {
                if (seen[(unsigned char)ch]) return true;
                seen[(unsigned char)ch] = true;
            }
            return false;
        }
        if (diff.size() != 2) return false;
        size_t first = diff[0], second = diff[1];
        return s[first] == goal[second] && s[second] == goal[first];
    }
};
