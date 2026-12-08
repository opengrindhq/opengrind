#include <cstdlib>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minMovesToCaptureTheQueen(int a, int b, int c, int d, int e, int f) {
        auto between = [](int x, int lo, int hi) { return min(lo, hi) < x && x < max(lo, hi); };
        bool rookSeesQueen = (a == e && !(c == a && between(d, b, f))) || (b == f && !(d == b && between(c, a, e)));
        bool bishopSeesQueen = abs(c - e) == abs(d - f) && !(between(a, c, e) && (a - c) * (f - d) == (b - d) * (e - c));
        return (rookSeesQueen || bishopSeesQueen) ? 1 : 2;
    }
};
