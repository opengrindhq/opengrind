class Solution {
public:
    double profitPercent(int cost) {
        double marked = cost * 120.0 / 100;
        double sold = marked * 90.0 / 100;
        return (sold - cost) / cost * 100;
    }
};
