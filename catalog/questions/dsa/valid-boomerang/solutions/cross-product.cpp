#include <utility>
#include <vector>
using namespace std;

class Solution {
    // How far across, and how far up, from one point to another.
    pair<int, int> step(const vector<int>& start, const vector<int>& end) {
        return {end[0] - start[0], end[1] - start[1]};
    }

public:
    bool isBoomerang(vector<vector<int>>& points) {
        const vector<int> &first = points[0], &second = points[1], &third = points[2];
        auto [across2, up2] = step(first, second);
        auto [across3, up3] = step(first, third);
        // Both steps run along one line exactly when these two match. No division, so a zero is fine.
        int product1 = across2 * up3;
        int product2 = across3 * up2;
        bool straight = product1 == product2;
        return !straight;
    }
};
