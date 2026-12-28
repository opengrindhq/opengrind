#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int secondsToRemoveOccurrences(string s) {
        int seconds = 0, zeros = 0;
        for (char ch : s) {
            if (ch == '0') {
                zeros++;
            } else if (zeros > 0) {
                int behind = seconds + 1;  // one second after the 1 ahead, at the earliest
                seconds = max(behind, zeros);
            }
        }
        return seconds;
    }
};
