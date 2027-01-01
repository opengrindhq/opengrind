#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestContinuousSubstring(string s) {
        int best = 0;
        int n = (int)s.size();
        for (int start = 0; start < n; start++) {
            int longest = 0; // the longest alphabetical substring that begins at start
            for (int end = start; end < n; end++) {
                string part = s.substr(start, end - start + 1);
                if (isAlphabetical(part)) {
                    longest = (int)part.size();
                }
            }
            best = max(best, longest);
        }
        return best;
    }

private:
    bool isAlphabetical(const string& part) {
        for (size_t k = 1; k < part.size(); k++) {
            if (part[k] - part[k - 1] != 1) return false;
        }
        return true;
    }
};
