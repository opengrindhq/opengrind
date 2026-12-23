#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string lastSubstring(string s) {
        int n = s.size();
        // i is the best start so far, j is the challenger, and k is how many letters from them have matched.
        int i = 0, j = 1, k = 0;
        while (j + k < n) {
            int p = i + k, q = j + k;
            if (s[p] == s[q]) {
                k++;
                continue;
            }
            if (s[p] < s[q]) {
                // Starts i to p are beaten. Land past them, and never on a start before j: those are out already.
                i = max(p + 1, j);
            } else {
                // Starts j to q are beaten.
                j = q + 1;
            }
            if (i == j) j++;
            k = 0;
        }
        return s.substr(i);
    }
};
