function numWaterBottles(numBottles, numExchange) {
    let drunk = numBottles;
    let empty = numBottles;
    while (empty >= numExchange) {
        const fresh = Math.floor(empty / numExchange);
        const left = empty % numExchange;
        drunk += fresh;
        empty = left + fresh;  // each new bottle leaves an empty too
    }
    return drunk;
}
