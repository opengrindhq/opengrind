#include <string>
using namespace std;

class Solution {
public:
    string pushDominoes(string dominoes) {
        // An added push at each end, facing out, so every stretch has two ends and nothing extra falls.
        string cells = "L" + dominoes + "R";
        int last = 0;  // position of the last push seen, the added one included
        for (int i = 1; i < (int)cells.size(); i++) {
            if (cells[i] == '.') continue;
            char left = cells[last], right = cells[i];
            int gap = i - last - 1;
            if (left == right) {
                for (int k = last + 1; k < i; k++) cells[k] = left;
            } else if (left == 'R' && right == 'L') {
                // The two waves meet in the middle; an odd middle domino stays standing.
                int half = gap / 2;
                for (int k = 0; k < half; k++) {
                    cells[last + 1 + k] = 'R';
                    cells[i - 1 - k] = 'L';
                }
            }
            last = i;
        }
        return cells.substr(1, cells.size() - 2);
    }
};
