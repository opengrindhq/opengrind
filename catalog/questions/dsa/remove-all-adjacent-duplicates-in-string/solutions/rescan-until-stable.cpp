#include <string>
using namespace std;

class Solution {
public:
    string removeDuplicates(string s) {
        bool changed = true;
        while (changed) {
            changed = false;
            string out;
            size_t i = 0;
            while (i < s.size()) {
                if (i + 1 < s.size() && s[i] == s[i + 1]) {
                    i += 2;
                    changed = true;
                } else {
                    out.push_back(s[i]);
                    i += 1;
                }
            }
            s = out;
        }
        return s;
    }
};
