class Solution {
public:
    int countShips(Sea& sea, vector<int> topRight, vector<int> bottomLeft) {
        if (topRight[0] < bottomLeft[0] || topRight[1] < bottomLeft[1] || !sea.hasShips(topRight, bottomLeft)) return 0;
        if (topRight == bottomLeft) return 1;
        int mx = (topRight[0] + bottomLeft[0]) / 2, my = (topRight[1] + bottomLeft[1]) / 2;
        return countShips(sea, {mx, my}, bottomLeft)
            + countShips(sea, topRight, {mx + 1, my + 1})
            + countShips(sea, {mx, topRight[1]}, {bottomLeft[0], my + 1})
            + countShips(sea, {topRight[0], my}, {mx + 1, bottomLeft[1]});
    }
};
