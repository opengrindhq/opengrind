class Solution {
public:
    int maxHeightOfTriangle(int red, int blue) {
        int best = 0;
        int starts[2][2] = {{red, blue}, {blue, red}};
        for (auto& start : starts) {
            int counts[2] = {start[0], start[1]};
            int row = 0;
            while (true) {
                row++;
                int side = (row - 1) % 2;
                if (counts[side] < row) break;
                counts[side] -= row;
            }
            best = max(best, row - 1);
        }
        return best;
    }
};
