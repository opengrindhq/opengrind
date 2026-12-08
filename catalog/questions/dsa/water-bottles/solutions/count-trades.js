function numWaterBottles(numBottles, numExchange) {
    // Each trade shrinks the pile of empties by numExchange - 1.
    return numBottles + Math.floor((numBottles - 1) / (numExchange - 1));
}
