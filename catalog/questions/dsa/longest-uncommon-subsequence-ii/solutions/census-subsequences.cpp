#include <algorithm>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findLongestUncommon(vector<string>& strs) {
        // Count, for every distinct string, how many entries can make it.
        unordered_map<string, int> owners;
        for (const string& s : strs) {
            unordered_set<string> found;
            for (int mask = 0; mask < (1 << s.size()); mask++) {
                string t;
                for (size_t i = 0; i < s.size(); i++) {
                    if (mask >> i & 1) {
                        t += s[i];
                    }
                }
                found.insert(t);
            }
            for (const string& t : found) {
                owners[t]++;
            }
        }
        int best = -1;
        for (const auto& [t, count] : owners) {
            if (count == 1) {
                best = max(best, (int)t.size());
            }
        }
        return best;
    }
};
