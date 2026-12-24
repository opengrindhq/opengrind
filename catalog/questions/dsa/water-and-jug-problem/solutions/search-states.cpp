class Solution {
public:
    bool canMeasureWater(int x, int y, int target) {
        // A state is how much water stands in each jug. The set keeps it as one number.
        unordered_set<int> seen = {0};
        queue<pair<int, int>> states;
        states.push({0, 0});
        while (!states.empty()) {
            auto [inX, inY] = states.front();
            states.pop();
            int total = inX + inY;
            if (total == target) return true;
            int xToY = min(inX, y - inY);
            int yToX = min(inY, x - inX);
            vector<pair<int, int>> moves = {
                {x, inY},
                {inX, y},
                {0, inY},
                {inX, 0},
                {inX - xToY, inY + xToY},
                {inX + yToX, inY - yToX},
            };
            for (auto [nextX, nextY] : moves) {
                if (seen.insert(nextX * (y + 1) + nextY).second) {
                    states.push({nextX, nextY});
                }
            }
        }
        return false;
    }
};
