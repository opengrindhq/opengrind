class Solution {
public:
    int totalMoney(int n) {
        int total = 0;
        for (int day = 0; day < n; day++) {
            // How many weeks came before this day, and how many days before it in its own week.
            int week = day / 7;
            int place = day % 7;
            int amount = week + place + 1;
            total += amount;
        }
        return total;
    }
};
