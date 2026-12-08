function minClimbCost(stairs, costOne, costTwo, costThree) {
    const INF = 2 ** 60;
    const shortArrival = new Array(stairs + 1).fill(INF);
    const longArrival = new Array(stairs + 1).fill(INF);
    shortArrival[0] = 0;
    for (let i = 1; i <= stairs; i++) {
        shortArrival[i] = Math.min(shortArrival[i - 1], longArrival[i - 1]) + costOne;
        if (i >= 2) longArrival[i] = Math.min(longArrival[i], shortArrival[i - 2] + costTwo);
        if (i >= 3) longArrival[i] = Math.min(longArrival[i], shortArrival[i - 3] + costThree);
    }
    return Math.min(shortArrival[stairs], longArrival[stairs]);
}
