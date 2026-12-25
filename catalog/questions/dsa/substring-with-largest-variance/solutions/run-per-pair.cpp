#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int largestVariance(string s) {
        int best = 0;
        for (char a = 'a'; a <= 'z'; a++) {
            for (char b = 'a'; b <= 'z'; b++) {
                if (a == b) continue;
                int run = 0;       // best total of a run ending here: a counts +1, b counts -1
                int withB = 0;     // the same, but only for runs that contain a b
                bool seenB = false;
                for (char c : s) {
                    if (c != a && c != b) continue;
                    int before = max(run, 0);  // a run below zero is dropped, so it brings 0
                    if (c == b) {
                        run = before - 1;
                        withB = run;
                        seenB = true;
                    } else {
                        run = before + 1;
                        if (seenB) withB++;
                    }
                    if (seenB && withB > best) best = withB;
                }
            }
        }
        return best;
    }
};
