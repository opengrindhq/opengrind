#include <vector>
using namespace std;

class Solution {
public:
    int maxCandies(vector<int>& status, vector<int>& candies, vector<vector<int>>& keys,
                   vector<vector<int>>& containedBoxes, vector<int>& initialBoxes) {
        int n = status.size();
        vector<bool> hasBox(n, false), hasKey(n, false), opened(n, false);
        for (int box : initialBoxes) hasBox[box] = true;
        int total = 0;
        bool moved = true;
        while (moved) {
            vector<int> newly;  // the boxes this sweep opens
            for (int box = 0; box < n; box++) {
                if (hasBox[box] && !opened[box] && (status[box] == 1 || hasKey[box])) {
                    opened[box] = true;
                    newly.push_back(box);
                    total += candies[box];
                    for (int key : keys[box]) hasKey[key] = true;
                    for (int inner : containedBoxes[box]) hasBox[inner] = true;
                }
            }
            moved = !newly.empty();  // a sweep that opens nothing means no later sweep can either
        }
        return total;
    }
};
