#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int findSubstringInWraparoundString(string s) {
        int n = s.size();
        // seen[c][k]: a valid piece of length k ending with letter c has been found.
        vector<vector<char>> seen(26, vector<char>(n + 1, 0));
        int total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                char ch = s[end];
                bool follows = true;
                if (end > start) {
                    char before = s[end - 1];
                    follows = (ch - before + 26) % 26 == 1;
                }
                if (!follows) {
                    break;
                }
                int letter = ch - 'a';
                int length = end - start + 1;
                bool found = seen[letter][length];
                if (!found) {
                    seen[letter][length] = 1;
                    total++;
                }
            }
        }
        return total;
    }
};
