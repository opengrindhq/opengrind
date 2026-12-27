#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPrintable(vector<vector<int>>& targetGrid) {
        int rows = (int)targetGrid.size(), cols = (int)targetGrid[0].size();
        int maxColour = 0;
        for (const auto& row : targetGrid)
            for (int colour : row) maxColour = max(maxColour, colour);

        // The smallest rectangle that holds every cell of each colour. bottom stays -1 for a colour not in the grid.
        vector<int> top(maxColour + 1, rows), bottom(maxColour + 1, -1);
        vector<int> left(maxColour + 1, cols), right(maxColour + 1, -1);
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int colour = targetGrid[r][c];
                top[colour] = min(top[colour], r);
                bottom[colour] = max(bottom[colour], r);
                left[colour] = min(left[colour], c);
                right[colour] = max(right[colour], c);
            }
        }
        vector<int> colours;
        for (int colour = 0; colour <= maxColour; colour++)
            if (bottom[colour] >= 0) colours.push_back(colour);

        // (under, over): over shows inside under's rectangle, so under is printed before over. Each fact once.
        vector<pair<int, int>> arrows;
        for (int under : colours) {
            vector<bool> inside(maxColour + 1, false);
            for (int r = top[under]; r <= bottom[under]; r++) {
                for (int c = left[under]; c <= right[under]; c++) {
                    int over = targetGrid[r][c];
                    if (over != under && !inside[over]) {
                        inside[over] = true;
                        arrows.push_back({under, over});
                    }
                }
            }
        }

        vector<vector<int>> after(maxColour + 1);  // the colours that wait for each one
        vector<int> waitingOn(maxColour + 1, 0);   // how many colours each one still waits for
        for (const auto& [first, later] : arrows) {
            after[first].push_back(later);
            waitingOn[later]++;
        }

        // Print a colour that waits for nothing, then release the colours it held back.
        vector<int> ready;
        for (int colour : colours)
            if (waitingOn[colour] == 0) ready.push_back(colour);
        int printed = 0;
        while (!ready.empty()) {
            int layer = ready.back();
            ready.pop_back();
            printed++;
            for (int later : after[layer])
                if (--waitingOn[later] == 0) ready.push_back(later);
        }
        return printed == (int)colours.size();
    }
};
