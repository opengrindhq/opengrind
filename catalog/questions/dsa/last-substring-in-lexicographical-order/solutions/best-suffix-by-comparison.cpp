#include <string>
using namespace std;

class Solution {
public:
    string lastSubstring(string s) {
        int n = s.size(), best = 0;
        for (int i = 1; i < n; i++) {
            string tail = s.substr(i), kept = s.substr(best);
            if (tail > kept) best = i;
        }
        return s.substr(best);
    }
};
