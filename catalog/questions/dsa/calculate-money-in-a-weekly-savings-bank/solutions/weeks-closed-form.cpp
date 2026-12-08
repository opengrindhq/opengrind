class Solution {
public:
    int totalMoney(int n) {
        int weeks = n / 7;
        int days = n % 7;
        // Full week i (counting from 0) puts in 7 * i + 28 in all.
        int full = 7 * weeks * (weeks - 1) / 2 + 28 * weeks;
        // The leftover days start at weeks + 1 and climb by one each day.
        int partial = days * (weeks + 1) + days * (days - 1) / 2;
        return full + partial;
    }
};
