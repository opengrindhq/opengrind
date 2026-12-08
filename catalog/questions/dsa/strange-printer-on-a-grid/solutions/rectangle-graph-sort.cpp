#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPrintable(vector<vector<int>>& targetGrid) {
        int maxColour = 0;
        for (const auto& row : targetGrid)
            for (int colour : row) maxColour = max(maxColour, colour);

        vector<int> top(maxColour + 1), bottom(maxColour + 1), left(maxColour + 1), right(maxColour + 1);
        vector<bool> present(maxColour + 1, false);
        for (int r = 0; r < (int)targetGrid.size(); r++) {
            for (int c = 0; c < (int)targetGrid[r].size(); c++) {
                int colour = targetGrid[r][c];
                if (!present[colour]) {
                    present[colour] = true;
                    top[colour] = bottom[colour] = r;
                    left[colour] = right[colour] = c;
                } else {
                    top[colour] = min(top[colour], r);
                    bottom[colour] = max(bottom[colour], r);
                    left[colour] = min(left[colour], c);
                    right[colour] = max(right[colour], c);
                }
            }
        }

        vector<vector<bool>> mustFollow(maxColour + 1, vector<bool>(maxColour + 1, false));
        vector<int> waitingOn(maxColour + 1, 0);
        for (int colour = 0; colour <= maxColour; colour++) {
            if (!present[colour]) continue;
            for (int r = top[colour]; r <= bottom[colour]; r++)
                for (int c = left[colour]; c <= right[colour]; c++) {
                    int other = targetGrid[r][c];
                    if (other != colour && !mustFollow[colour][other]) {
                        mustFollow[colour][other] = true;
                        waitingOn[other]++;
                    }
                }
        }

        vector<int> ready;
        int total = 0;
        for (int colour = 0; colour <= maxColour; colour++) {
            if (!present[colour]) continue;
            total++;
            if (waitingOn[colour] == 0) ready.push_back(colour);
        }
        int printed = 0;
        while (!ready.empty()) {
            int colour = ready.back();
            ready.pop_back();
            printed++;
            for (int other = 0; other <= maxColour; other++)
                if (mustFollow[colour][other] && --waitingOn[other] == 0) ready.push_back(other);
        }
        return printed == total;
    }
};
