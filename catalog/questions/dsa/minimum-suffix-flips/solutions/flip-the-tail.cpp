#include <string>
using namespace std;

class Solution {
public:
    int minFlips(string target) {
        int n = target.size();
        string s(n, '0');
        int flips = 0;
        for (int i = 0; i < n; i++) {
            if (s[i] != target[i]) {
                // Bits before i are right already, so only a flip starting at i can fix this one.
                for (int j = i; j < n; j++) {
                    s[j] = s[j] == '0' ? '1' : '0';
                }
                flips++;
            }
        }
        return flips;
    }
};
