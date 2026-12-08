class Solution {
public:
    int travelCost(int r1, int r2, int n, int x) {
        int hours = (x + 59) / 60;
        if (hours <= n) return hours * r1;
        return n * r1 + (hours - n) * r2;
    }
};
