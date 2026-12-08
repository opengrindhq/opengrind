#include <algorithm>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int maxFreq(string s, int maxLetters, int minSize, int maxSize) {
        unordered_map<string, int> counts;
        int best = 0;
        for (int start = 0; start + minSize <= (int) s.size(); start++) {
            string piece = s.substr(start, minSize);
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
        return best;
    }
};
