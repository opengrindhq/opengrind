class Solution {
public:
    int canReach(int x, int y) {
        return (x == y || (y > x && y % 2 == 0)) ? 1 : 0;
    }
};
