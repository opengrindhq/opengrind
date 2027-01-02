#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maximumLength(string s) {
        int n = (int)s.size();
        // For each letter, the three longest blocks seen so far, longest first.
        int tops[26][3] = {};
        int start = 0;
        while (start < n) {
            char letter = s[start];
            int end = start;
            while (end < n && s[end] == letter) end++;
            int length = end - start;
            int *top = tops[letter - 'a'];
            // Put the block in its place; the shorter one moves down, and a fourth drops out.
            for (int p = 0; p < 3; p++) {
                if (length > top[p]) swap(length, top[p]);
            }
            start = end;
        }
        int best = -1;
        for (auto &top : tops) {
            int longest = top[0], second = top[1], third = top[2];
            // Three copies in one block, two and one, or one in each of three blocks.
            for (int k : {longest - 2, min(longest - 1, second), third}) {
                if (k >= 1) best = max(best, k);
            }
        }
        return best;
    }
};
