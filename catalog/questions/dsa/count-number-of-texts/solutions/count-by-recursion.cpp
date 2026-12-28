#include <string>
using namespace std;

class Solution {
public:
    int countTexts(string pressedKeys) {
        return (int)ways(pressedKeys, 0);
    }

private:
    static const long long MOD = 1000000007LL;

    // The messages that the presses from start to the end can spell.
    long long ways(const string& pressedKeys, int start) {
        int n = pressedKeys.size();
        if (start == n) {
            return 1;  // nothing is left: the message is finished, which is one way
        }
        int longest = (pressedKeys[start] == '7' || pressedKeys[start] == '9') ? 4 : 3;
        long long total = 0;
        for (int length = 1; length <= longest; length++) {
            int end = start + length;
            if (end > n || pressedKeys[end - 1] != pressedKeys[start]) {
                break;  // no more presses of this key
            }
            string letter = pressedKeys.substr(start, length);  // the presses that make the first letter
            long long rest = ways(pressedKeys, end);  // the messages the presses after it can spell
            total += rest;
        }
        long long count = total % MOD;
        return count;
    }
};
