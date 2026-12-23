#include <algorithm>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int longestSubstringAtMostK(string s, int k) {
        int n = (int)s.size(), best = 0;
        for (int start = 0; start < n; start++) {
            int fits = 0;
            for (int end = start; end < n; end++) {
                int length = end - start + 1;
                string piece = s.substr(start, length);
                int distinct = (int)unordered_set<char>(piece.begin(), piece.end()).size();
                if (distinct <= k) fits = length;
            }
            best = max(best, fits);
        }
        return best;
    }
};
