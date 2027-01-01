#include <string>
using namespace std;

class Solution {
public:
    string longestRun(string text) {
        int n = text.size();
        int bestStart = 0, bestLen = 1;
        for (int start = 0; start < n; start++) {
            int end = start + 1;
            while (end < n && text[end] == text[start]) {
                end++;
            }
            int length = end - start;
            if (length >= bestLen) {
                bestStart = start;
                bestLen = length;
            }
        }
        return text.substr(bestStart, bestLen);
    }
};
