#include <string>
using namespace std;

class Solution {
public:
    string findLexSmallestString(string s, int a, int b) {
        int n = s.size();
        int step = gcdOf(b, n);
        int unit = gcdOf(a, 10);
        string best;
        bool found = false;
        for (int turn = 0; turn < n; turn += step) {
            string rotated = s.substr(n - turn) + s.substr(0, n - turn);
            for (int evenAdd = 0; evenAdd < 10; evenAdd += unit) {
                // Only an odd rotation can move a digit from an even position to an odd one.
                if (b % 2 == 0 && evenAdd != 0) continue;
                for (int oddAdd = 0; oddAdd < 10; oddAdd += unit) {
                    string cand = rotated;
                    for (int i = 0; i < n; i++) {
                        int shift = (i % 2 == 0) ? evenAdd : oddAdd;
                        cand[i] = char('0' + (rotated[i] - '0' + shift) % 10);
                    }
                    if (!found || cand < best) {
                        best = cand;
                        found = true;
                    }
                }
            }
        }
        return best;
    }

private:
    static int gcdOf(int x, int y) {
        return y == 0 ? x : gcdOf(y, x % y);
    }
};
