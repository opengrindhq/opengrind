#include <string>
using namespace std;

class Solution {
public:
    string longestRun(string text) {
        int n = text.size();
        int bestStart = 0, bestLen = 1, start = 0;
        for (int i = 1; i <= n; i++) {
            if (i == n || text[i] != text[start]) {
                int length = i - start;
                if (length >= bestLen) {
                    bestStart = start;
                    bestLen = length;
                }
                start = i;
            }
        }
        return text.substr(bestStart, bestLen);
    }
};
