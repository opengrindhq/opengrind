class Solution {
public:
    int arrangeCoins(int n) {
        int rows = 0, row_size = 1, placed = 0;
        for (int coin = 0; coin < n; coin++) {
            placed++;
            if (placed == row_size) {  // the row is full: count it and start one a coin longer
                rows++;
                row_size++;
                placed = 0;
            }
        }
        return rows;
    }
};
