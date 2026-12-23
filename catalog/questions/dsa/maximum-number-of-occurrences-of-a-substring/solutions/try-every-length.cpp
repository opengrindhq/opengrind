#include <algorithm>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int maxFreq(string s, int maxLetters, int minSize, int maxSize) {
        int best = 0;
        // Every allowed length gets its own full pass over the string.
        for (int size = minSize; size <= maxSize; size++) {
            unordered_map<string, int> counts;
            for (int start = 0; start + size <= (int) s.size(); start++) {
                string piece = s.substr(start, size);
                bool seen[26] = {};
                int distinct = 0;
                for (char ch : piece) {
                    if (!seen[ch - 'a']) {
                        seen[ch - 'a'] = true;
                        distinct++;
                    }
                }
                if (distinct <= maxLetters) best = max(best, ++counts[piece]);
            }
        }
        return best;
    }
};
