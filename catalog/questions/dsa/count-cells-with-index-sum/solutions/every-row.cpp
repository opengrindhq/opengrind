class Solution {
public:
    long long countCells(long long n, long long q) {
        long long count = 0;
        for (long long row = 1; row <= n; row++) {
            long long column = q - row;
            if (1 <= column && column <= n) count++;
        }
        return count;
    }
};
