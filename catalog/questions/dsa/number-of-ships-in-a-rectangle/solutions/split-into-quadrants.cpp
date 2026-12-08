class Solution {
public:
    int countShips(Sea& sea, vector<int>& topRight, vector<int>& bottomLeft) {
        return countIn(sea, topRight[0], topRight[1], bottomLeft[0], bottomLeft[1]);
    }

private:
    // The rectangle with corners (x1, y1) and (x2, y2), both included.
    int countIn(Sea& sea, int x2, int y2, int x1, int y1) {
        if (x1 > x2 || y1 > y2) return 0;
        vector<int> top{x2, y2};
        vector<int> bottom{x1, y1};
        if (!sea.hasShips(top, bottom)) return 0;
        if (x1 == x2 && y1 == y2) return 1;
        int mx = (x1 + x2) / 2;
        int my = (y1 + y2) / 2;
        return countIn(sea, mx, my, x1, y1)
            + countIn(sea, x2, my, mx + 1, y1)
            + countIn(sea, mx, y2, x1, my + 1)
            + countIn(sea, x2, y2, mx + 1, my + 1);
    }
};
