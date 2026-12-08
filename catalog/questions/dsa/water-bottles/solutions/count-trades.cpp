class Solution {
public:
    int numWaterBottles(int numBottles, int numExchange) {
        // Each trade shrinks the pile of empties by numExchange - 1.
        return numBottles + (numBottles - 1) / (numExchange - 1);
    }
};
