class Solution {
public:
    int numWaterBottles(int numBottles, int numExchange) {
        int drunk = numBottles;
        int empty = numBottles;
        while (empty >= numExchange) {
            int fresh = empty / numExchange;
            int left = empty % numExchange;
            drunk += fresh;
            empty = left + fresh;  // each new bottle leaves an empty too
        }
        return drunk;
    }
};
