#include <string>
using namespace std;

class Solution {
public:
    bool isValid(string s) {
        bool changed = true;
        while (changed && !s.empty()) {
            changed = false;
            string out;
            size_t i = 0;
            while (i < s.size()) {
                if (s.compare(i, 3, "abc") == 0) {
                    i += 3;
                    changed = true;
                } else {
                    out.push_back(s[i]);
                    i += 1;
                }
            }
            s = out;
        }
        return s.empty();
    }
};
