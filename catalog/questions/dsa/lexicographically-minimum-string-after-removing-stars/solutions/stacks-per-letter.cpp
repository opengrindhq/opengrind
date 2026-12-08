#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string clearStars(string s) {
        vector<vector<int>> stacks(26);
        vector<bool> removed(s.size(), false);
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] == '*') {
                removed[i] = true;
                for (int c = 0; c < 26; c++) {
                    if (!stacks[c].empty()) {
                        removed[stacks[c].back()] = true;
                        stacks[c].pop_back();
                        break;
                    }
                }
            } else {
                stacks[s[i] - 'a'].push_back(i);
            }
        }
        string out;
        for (int i = 0; i < (int)s.size(); i++) {
            if (!removed[i]) out += s[i];
        }
        return out;
    }
};
