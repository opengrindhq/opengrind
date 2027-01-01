#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    int countSquares(vector<int>& xs, vector<int>& ys) {
        int n = xs.size();
        auto gap = [&](int p, int q) {
            int dx = xs[p] - xs[q], dy = ys[p] - ys[q];
            return dx * dx + dy * dy;
        };
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    for (int l = k + 1; l < n; l++) {
                        array<int, 6> gaps = {gap(i, j), gap(i, k), gap(i, l), gap(j, k), gap(j, l), gap(k, l)};
                        sort(gaps.begin(), gaps.end());
                        int side = gaps[0], diagonal = gaps[5];
                        if (gaps[3] == side && gaps[4] == diagonal && diagonal == 2 * side) count++;
                    }
                }
            }
        }
        return count;
    }
};
