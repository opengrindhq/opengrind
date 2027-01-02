#include <vector>
using namespace std;

class Solution {
public:
    bool canFirstPlayerWin(vector<int>& room1, vector<int>& room2) {
        return firstOutlasts(room1, room2) || firstOutlasts(room2, room1);
    }

private:
    bool firstOutlasts(const vector<int>& firstRoom, const vector<int>& secondRoom) {
        vector<int> firstLeft = firstRoom;
        vector<int> secondLeft = secondRoom;
        while (takeOne(firstLeft)) {
            if (!takeOne(secondLeft)) return true; // the second player can't move
        }
        return false; // the first player can't move
    }

    bool takeOne(vector<int>& baskets) {
        while (!baskets.empty() && baskets.back() <= 0) baskets.pop_back(); // this basket is empty
        if (baskets.empty()) return false;
        baskets.back()--;
        return true;
    }
};
