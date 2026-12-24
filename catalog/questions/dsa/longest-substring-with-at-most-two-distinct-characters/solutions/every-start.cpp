#include <algorithm>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int longestTwoDistinct(string s) {
        int best = 0;
        for (int start = 0; start < (int)s.size(); start++) {
            unordered_set<char> seen;
            int length = 0;
            for (int end = start; end < (int)s.size(); end++) {
                char ch = s[end];
                seen.insert(ch);
                if (seen.size() > 2) break;
                length = end - start + 1;
            }
            best = max(best, length);
        }
        return best;
    }
};
