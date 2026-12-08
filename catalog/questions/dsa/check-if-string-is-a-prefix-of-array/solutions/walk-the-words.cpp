#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPrefixString(string s, vector<string>& words) {
        size_t pos = 0;
        for (const string& word : words) {
            if (pos + word.size() > s.size() || s.compare(pos, word.size(), word) != 0) {
                return false;
            }
            pos += word.size();
            if (pos == s.size()) {
                return true;
            }
        }
        return false;
    }
};
