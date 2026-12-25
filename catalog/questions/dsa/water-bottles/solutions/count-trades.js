function numWaterBottles(numBottles, numExchange) {
    const rest = numBottles - 1;   // one empty is put aside
    const cost = numExchange - 1;  // a trade uses the one aside and gives one back
    const trades = Math.floor(rest / cost);
    return numBottles + trades;
}
