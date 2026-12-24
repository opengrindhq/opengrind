#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int leastBricks(vector<vector<int>>& wall) {
        // Positions can pass 2^31, so they are held in a long long.
        long long width = 0;
        for (int brick : wall[0]) width += brick;
        int fewest = (int)wall.size();
        for (long long line = 1; line < width; line++) {
            vector<int> cut;  // the rows whose brick this line crosses
            for (int i = 0; i < (int)wall.size(); i++) {
                long long position = 0;
                for (int brick : wall[i]) {
                    position += brick;
                    if (position >= line) break;
                }
                // The brick reached ends past the line, so the line runs through it.
                if (position > line) cut.push_back(i);
            }
            fewest = min(fewest, (int)cut.size());
        }
        return fewest;
    }
};
