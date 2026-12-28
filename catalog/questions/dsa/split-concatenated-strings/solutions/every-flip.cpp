#include <algorithm>
#include <string>
#include <vector>
using namespace std;

string reversedCopy(string s) {
    reverse(s.begin(), s.end());
    return s;
}

class Solution {
public:
    string splitLoopMax(vector<string>& strings) {
        int n = strings.size();
        string best = "";
        // Bit k of flips says whether piece k is flipped.
        for (long long flips = 0; flips < (1LL << n); flips++) {
            string loop;
            for (int k = 0; k < n; k++) {
                bool flipped = flips >> k & 1;
                loop += flipped ? reversedCopy(strings[k]) : strings[k];
            }
            // The largest line from this ring: every cut, read both ways round.
            string top = "";
            for (const string& text : {loop, reversedCopy(loop)}) {
                for (int j = 0; j < (int)text.size(); j++) {
                    string cand = text.substr(j) + text.substr(0, j);
                    if (cand > top) top = cand;
                }
            }
            if (top > best) best = top;
        }
        return best;
    }
};
