class Solution {
public:
    int totalSalary(int basic, char grade) {
        int allowance = grade == 'A' ? 1700 : grade == 'B' ? 1500 : 1300;
        return (159 * basic + 100 * allowance + 50) / 100;
    }
};
