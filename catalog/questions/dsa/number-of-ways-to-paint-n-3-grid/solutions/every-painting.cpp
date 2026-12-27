#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int numOfWays(int n) {
        const int MOD = 1000000007;
        // Every way to paint one row: six rows of two colors, then six rows of three colors.
        const vector<string> rows = {"RYR", "RGR", "YRY", "YGY", "GRG", "GYG",
                                     "RYG", "RGY", "YRG", "YGR", "GRY", "GYR"};
        // A painting is a list of places in rows, from the top row down.
        vector<vector<int>> paintings;
        for (int first = 0; first < (int)rows.size(); first++) paintings.push_back({first});
        for (int row = 2; row <= n; row++) {
            vector<vector<int>> longer;
            for (const vector<int>& painting : paintings) {
                const string& above = rows[painting.back()];
                for (int place = 0; place < (int)rows.size(); place++) {
                    const string& below = rows[place];
                    if (above[0] != below[0] && above[1] != below[1] && above[2] != below[2]) {
                        longer.push_back(painting);
                        longer.back().push_back(place);
                    }
                }
            }
            paintings = move(longer);
        }
        int total = (int)(paintings.size() % MOD);
        return total;
    }
};
