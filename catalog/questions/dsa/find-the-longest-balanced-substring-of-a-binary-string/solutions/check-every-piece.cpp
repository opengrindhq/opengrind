#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int findTheLongestBalancedSubstring(string s) {
        int n = s.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int longest = 0;  // the longest balanced piece from this start
            for (int end = start + 1; end < n; end += 2) {
                int length = end - start + 1;
                int half = length / 2;
                string piece = s.substr(start, length);
                if (piece == string(half, '0') + string(half, '1')) longest = length;
            }
            best = max(best, longest);
        }
        return best;
    }
};
