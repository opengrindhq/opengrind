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
        for (const string& piece : forbidden) {
            longestPiece = max(longestPiece, (int)piece.size());
        }
        int start = 0, best = 0;
        for (int end = 0; end < (int)word.size(); end++) {
            for (int size = 1; size <= min(longestPiece, end + 1); size++) {
                if (banned.count(word.substr(end - size + 1, size))) {
                    start = max(start, end - size + 2);
                }
            }
            best = max(best, end - start + 1);
        }
        return best;
    }
};
