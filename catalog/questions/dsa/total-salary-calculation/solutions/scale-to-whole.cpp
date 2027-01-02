class Solution {
public:
    int totalSalary(int basic, char grade) {
        int allowance = grade == 'A' ? 1700 : grade == 'B' ? 1500 : 1300;
        // Percent of basic: 100 + 20 + 50 - 11 = 159. One percent of a unit is one hundredth.
        int hundredths = 159 * basic + 100 * allowance;
        // A leftover of 50 or more carries one more whole unit.
        return (hundredths + 50) / 100;
    }
};
