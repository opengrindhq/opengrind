#include <string>
using namespace std;

class Solution {
public:
    int countPalindromicSubsequence(string s) {
        int total = 0;
        for (char end = 'a'; end <= 'z'; end++) {
            for (char middle = 'a'; middle <= 'z'; middle++) {
                char target[3] = {end, middle, end};
                // Read the word once, matching the target letters in order.
                int matched = 0;
                for (char letter : s) {
                    if (letter == target[matched]) {
                        matched++;
                        if (matched == 3) break;
                    }
                }
                if (matched == 3) total++;
            }
        }
        return total;
    }
};
