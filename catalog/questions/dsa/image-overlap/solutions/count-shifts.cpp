#include <algorithm>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int largestOverlap(vector<vector<int>>& img1, vector<vector<int>>& img2) {
        vector<pair<int, int>> black1, black2;
        for (int r = 0; r < (int)img1.size(); r++)
            for (int c = 0; c < (int)img1[r].size(); c++)
                if (img1[r][c] == 1) black1.push_back({r, c});
        for (int r = 0; r < (int)img2.size(); r++)
            for (int c = 0; c < (int)img2[r].size(); c++)
                if (img2[r][c] == 1) black2.push_back({r, c});
        unordered_map<int, int> slides;
        int best = 0;
        for (auto [r1, c1] : black1) {
            for (auto [r2, c2] : black2) {
                // The one slide that puts the first cell on top of the second.
                int dr = r2 - r1, dc = c2 - c1;
                // One number for the pair (dr, dc). Both lie between -29 and 29, so no two slides share a key.
                int key = (dr + 64) * 128 + (dc + 64);
                int count = ++slides[key];
                best = max(best, count);
            }
        }
        return best;
    }
};
