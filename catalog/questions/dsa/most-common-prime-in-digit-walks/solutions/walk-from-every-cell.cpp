#include <map>
#include <vector>
using namespace std;

class Solution {
    const vector<pair<int, int>> directions = {{-1, -1}, {-1, 0}, {-1, 1}, {0, -1}, {0, 1}, {1, -1}, {1, 0}, {1, 1}};

    // The smallest number from 2 up that divides value. A prime has only itself.
    int smallestDivisor(int value) {
        for (int d = 2; d * d <= value; d++)
            if (value % d == 0) return d;
        return value;
    }

public:
    int mostCommonPrime(vector<vector<int>>& mat) {
        int rows = mat.size(), cols = mat[0].size();
        map<int, int> counts;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                for (auto [dr, dc] : directions) {
                    // A single digit is never above 10, so the first number to test has two digits.
                    int value = mat[r][c], y = r + dr, x = c + dc;
                    while (y >= 0 && y < rows && x >= 0 && x < cols) {
                        value = value * 10 + mat[y][x];
                        int divisor = smallestDivisor(value);
                        if (divisor == value) {
                            int times = counts[value] + 1;
                            counts[value] = times;
                        }
                        y += dr;
                        x += dc;
                    }
                }
        // The most appearances first, then the larger prime.
        int best = -1, bestTimes = 0;
        for (auto [prime, times] : counts)
            if (times > bestTimes || (times == bestTimes && prime > best)) {
                best = prime;
                bestTimes = times;
            }
        return best;
    }
};
