#include <string>
#include <vector>
using namespace std;

class Solution {
    static constexpr long long MOD = 1000000007LL;
    int rows = 0, cols = 0;

    // Apples in rows [r1, r2) and columns [c1, c2), counted cell by cell.
    int apples(const vector<string>& pizza, int r1, int c1, int r2, int c2) {
        int held = 0;
        for (int r = r1; r < r2; r++)
            for (int c = c1; c < c2; c++)
                if (pizza[r][c] == 'A') held++;
        return held;
    }

    // Ways to cut the piece from row r, column c down to the bottom-right corner into `pieces` pieces.
    // Nothing is remembered, so the same corner is worked out again and again.
    long long count(const vector<string>& pizza, int r, int c, int pieces) {
        if (pieces == 1) return apples(pizza, r, c, rows, cols) > 0 ? 1 : 0;
        long long total = 0;
        string side = "top";
        for (int x = r + 1; x < rows; x++) {
            int taken = x - r;
            int strip = apples(pizza, r, c, x, cols);
            long long found = strip > 0 ? count(pizza, x, c, pieces - 1) : 0;
            long long sofar = total + found;
            total = sofar;
        }
        side = "left";
        for (int y = c + 1; y < cols; y++) {
            int taken = y - c;
            int strip = apples(pizza, r, c, rows, y);
            long long found = strip > 0 ? count(pizza, r, y, pieces - 1) : 0;
            long long sofar = total + found;
            total = sofar;
        }
        return total % MOD;
    }

public:
    int ways(vector<string>& pizza, int k) {
        rows = pizza.size();
        cols = pizza[0].size();
        long long answer = count(pizza, 0, 0, k);
        return (int)answer;
    }
};
