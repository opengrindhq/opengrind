class Solution {
public:
    int maxBottlesDrunk(int numBottles, int numExchange) {
        int drunk = numBottles, empty = numBottles, price = numExchange;
        while (empty >= price) {
            // Pay `price` empties, drink the full bottle, and it comes back as one empty.
            empty = empty - price + 1;
            drunk++;
            price++;
        }
        return drunk;
    }
};
