#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    long long maximumSubsequenceCount(string text, string pattern) {
        char first = pattern[0], second = pattern[1];
        long long pairs = 0, seenFirst = 0, seenSecond = 0;
        for (char ch : text) {
            if (ch == second) {
                pairs += seenFirst;
                seenSecond++;
            }
            if (ch == first) seenFirst++;
        }
        return pairs + max(seenFirst, seenSecond);
    }
};
