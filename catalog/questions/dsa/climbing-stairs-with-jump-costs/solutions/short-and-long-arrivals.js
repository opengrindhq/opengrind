function minClimbCost(stairs, costOne, costTwo, costThree) {
    const INF = 2 ** 60;
    const shortArrival = new Array(stairs + 1).fill(INF);
    const longArrival = new Array(stairs + 1).fill(INF);
    shortArrival[0] = 0;  // the ground: any jump may start here
    for (let i = 1; i <= stairs; i++) {
        // A 1-step jump may follow any jump.
        const before = Math.min(shortArrival[i - 1], longArrival[i - 1]);
        const byOne = before + costOne;
        shortArrival[i] = byOne;
        // A long jump may not follow a long jump, so it reads shortArrival only.
        const byTwo = i >= 2 ? shortArrival[i - 2] + costTwo : INF;
        const byThree = i >= 3 ? shortArrival[i - 3] + costThree : INF;
        const byLong = Math.min(byTwo, byThree);
        longArrival[i] = byLong;
    }
    const answer = Math.min(shortArrival[stairs], longArrival[stairs]);
    return answer;
}
