class Solution {
public:
    int numWaterBottles(int numBottles, int numExchange) {
        int rest = numBottles - 1;   // one empty is put aside
        int cost = numExchange - 1;  // a trade uses the one aside and gives one back
        int trades = rest / cost;
        return numBottles + trades;
    }
};
