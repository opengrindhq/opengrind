#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkValidCuts(int n, vector<vector<int>>& rectangles) {
        return linesBetween(rectangles, 0, 2) >= 2 || linesBetween(rectangles, 1, 3) >= 2;
    }

private:
    // Count the places along one direction where a line fits: every block so far ends before the next one starts.
    int linesBetween(vector<vector<int>> blocks, int lo, int hi) {
        sort(blocks.begin(), blocks.end(),
             [lo](const vector<int>& a, const vector<int>& b) { return a[lo] < b[lo]; });
        int furthest = blocks[0][hi];
        int places = 0;
        for (size_t i = 1; i < blocks.size(); i++) {
            if (blocks[i][lo] >= furthest) places++;
            furthest = max(furthest, blocks[i][hi]);
        }
        return places;
    }
};
