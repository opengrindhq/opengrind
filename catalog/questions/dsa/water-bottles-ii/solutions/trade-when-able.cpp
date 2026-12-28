class Solution {
public:
    int maxBottlesDrunk(int numBottles, int numExchange) {
        int drunk = numBottles, empty = numBottles, price = numExchange;
        while (empty >= price) {
            int left = empty - price;
            empty = left + 1; // the new bottle, once drunk, is an empty too
            drunk++;
            price++;
        }
        return drunk;
    }
};
