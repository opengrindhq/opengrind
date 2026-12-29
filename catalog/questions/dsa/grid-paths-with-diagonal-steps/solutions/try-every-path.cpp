#include <vector>
using namespace std;

class Solution {
    static constexpr long long mod = 1000000007LL;
    int w = 0, h = 0, a = 0, b = 0;

    // Of the paths from (x, y) to the end: how many there are, and how many visit (a, b).
    vector<int> walk(int x, int y, bool seen) {
        seen = seen || (x == a && y == b);
        if (x == w - 1) {
            int ended = y == 0 ? 1 : 0;  // only row 0 is the end
            return {ended, seen ? ended : 0};
        }
        long long total = 0, through = 0;
        for (int step = -1; step <= 1; step++) {
            int nextY = y + step;
            if (nextY >= 0 && nextY < h) {
                vector<int> found = walk(x + 1, nextY, seen);
                total += found[0];
                through += found[1];
            }
        }
        return {(int)(total % mod), (int)(through % mod)};
    }

public:
    vector<int> countPaths(int w, int h, int a, int b) {
        this->w = w;
        this->h = h;
        this->a = a;
        this->b = b;
        vector<int> answer = walk(0, 0, false);
        return answer;
    }
};
