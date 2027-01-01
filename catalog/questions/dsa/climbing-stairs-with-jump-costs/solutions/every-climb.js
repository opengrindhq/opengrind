function minClimbCost(stairs, costOne, costTwo, costThree) {
    const costs = [costOne, costTwo, costThree];

    // The least cost from this stair to the top. afterLong: the jump that landed here was long.
    function cheapestFrom(stair, afterLong) {
        if (stair >= stairs) return 0;
        const ways = [];
        for (let jump = 1; jump <= 3; jump++) {
            if (stair + jump > stairs) continue;  // it would overshoot the top
            if (jump > 1 && afterLong) continue;  // two long jumps in a row
            const rest = cheapestFrom(stair + jump, jump > 1);
            ways.push(costs[jump - 1] + rest);
        }
        const answer = Math.min(...ways);
        return answer;
    }

    const total = cheapestFrom(0, false);  // from the ground, any jump may come first
    return total;
}
