#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int findLongestUncommon(vector<string>& strs) {
        int best = -1;
        for (size_t i = 0; i < strs.size(); i++) {
            bool uncommon = true;
            for (size_t j = 0; j < strs.size() && uncommon; j++) {
                // An equal entry at another position can make strs[i], so it rules it out.
                if (i != j && isSubsequence(strs[i], strs[j])) {
                    uncommon = false;
                }
            }
            if (uncommon) {
                best = max(best, (int)strs[i].size());
            }
        }
        return best;
    }

private:
    static bool isSubsequence(const string& s, const string& t) {
        size_t i = 0;
        for (size_t j = 0; j < t.size() && i < s.size(); j++) {
            if (s[i] == t[j]) {
                i++;
            }
        }
        return i == s.size();
    }
};
