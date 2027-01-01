#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countSpecialPalindromes(string s) {
        vector<char> chars;  // the letter of each block
        vector<int> lens;    // the length of each block
        for (char c : s) {
            if (!chars.empty() && chars.back() == c) {
                lens.back()++;
            } else {
                chars.push_back(c);
                lens.push_back(1);
            }
        }
        int m = lens.size();
        int same = 0; // substrings of one repeated letter
        // Pick a start and a later end inside one block.
        for (int k = 0; k < m; k++) {
            int own = lens[k] * (lens[k] - 1) / 2;
            same += own;
        }
        int total = same;
        // A different middle letter must be a block of one.
        for (int j = 1; j + 1 < m; j++) {
            int before = j - 1;
            int after = j + 1;
            int grow = 0;
            if (lens[j] == 1 && chars[before] == chars[after]) {
                grow = min(lens[before], lens[after]);
            }
            total += grow;
        }
        return total;
    }
};
