#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestValidSubstring(string word, vector<string>& forbidden) {
        unordered_set<string> banned(forbidden.begin(), forbidden.end());
        int longestPiece = 0;
        for (const string& text : forbidden) {
            longestPiece = max(longestPiece, (int)text.size());
        }
        int start = 0, best = 0;  // the stretch runs from start to the current letter
        for (int end = 0; end < (int)word.size(); end++) {
            int hit = -1;  // where a forbidden string that ends here begins: the last such place, or -1 for none
            for (int size = 1; size <= min(longestPiece, end + 1); size++) {
                int first = end - size + 1;
                string piece = word.substr(first, size);
                if (banned.count(piece)) {
                    hit = max(hit, first);
                }
            }
            start = max(start, hit + 1);
            int length = end - start + 1;
            best = max(best, length);
        }
        return best;
    }
};
