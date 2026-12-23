#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int lastStoneWeight(vector<int>& stones) {
        vector<int> pile = stones;
        while (pile.size() > 1) {
            vector<int> ordered = pile;
            sort(ordered.begin(), ordered.end(), greater<int>());  // the whole pile again, heaviest first
            int heavier = ordered[0];
            int lighter = ordered[1];
            int leftover = heavier - lighter;
            pile.assign(ordered.begin() + 2, ordered.end());
            if (leftover > 0) {
                pile.push_back(leftover);
            }
        }
        return pile.empty() ? 0 : pile[0];
    }
};
