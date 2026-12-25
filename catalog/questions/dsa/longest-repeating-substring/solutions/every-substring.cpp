#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int longestRepeatingSubstring(string s) {
        int n = s.size();
        for (int length = n - 1; length > 0; length--) {
            unordered_set<string> seen;
            for (int start = 0; start <= n - length; start++) {
                string piece = s.substr(start, length);
                if (seen.count(piece)) return length;
                seen.insert(piece);
            }
        }
        return 0;
    }
};
