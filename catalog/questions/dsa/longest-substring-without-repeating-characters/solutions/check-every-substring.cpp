#include <algorithm>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int lengthOfLongestSubstring(string s) {
        int best = 0;
        int n = (int)s.size();
        for (int start = 0; start < n; start++) {
            for (int end = start + 1; end <= n; end++) {
                string piece = s.substr(start, end - start);
                unordered_set<char> letters(piece.begin(), piece.end());
                if ((int)letters.size() == (int)piece.size()) {
                    best = max(best, (int)piece.size());
                }
            }
        }
        return best;
    }
};
