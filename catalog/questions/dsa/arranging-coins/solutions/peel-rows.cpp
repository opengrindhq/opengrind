class Solution {
public:
    int arrangeCoins(int n) {
        int rows = 0;
        while (n >= rows + 1) {  // enough coins are left for the next row
            rows++;
            n -= rows;
        }
        return rows;
    }
};
