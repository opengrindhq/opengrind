#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // One square that has stopped: the ground it covers and the height of its top.
    struct Square {
        long long left, right, top;
    };

public:
    vector<int> fallingSquares(vector<vector<int>>& positions) {
        vector<Square> landed;
        long long best = 0;
        vector<int> answer;
        for (const vector<int>& position : positions) {
            long long left = position[0], side = position[1];
            long long right = left + side;
            long long base = 0;  // the ground, until a landed square is found beneath
            for (const Square& other : landed) {
                if (other.left < right && left < other.right) base = max(base, other.top);
            }
            long long top = base + side;
            landed.push_back({left, right, top});
            best = max(best, top);
            answer.push_back((int)best);
        }
        return answer;
    }
};
