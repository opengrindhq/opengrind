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
                seconds = max(seconds + 1, zeros);
            }
        }
        return seconds;
    }
};
