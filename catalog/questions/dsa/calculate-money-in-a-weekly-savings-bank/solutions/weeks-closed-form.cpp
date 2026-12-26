class Solution {
public:
    int totalMoney(int n) {
        int weeks = n / 7;
        int days = n % 7;
        // Week 1 puts in 28. Each later full week puts in 7 more than the one before it.
        int base = 28 * weeks;
        int extra = 7 * weeks * (weeks - 1) / 2;
        int full = extra + base;
        // Leftover day 1 puts in weeks + 1. Each later one puts in 1 more than the day before it.
        int flat = days * (weeks + 1);
        int climb = days * (days - 1) / 2;
        int partial = flat + climb;
        return full + partial;
    }
};
