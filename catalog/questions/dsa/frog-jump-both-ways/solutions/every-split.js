function jumpLengths(trip) {
    return trip.slice(1).map((stone, k) => stone - trip[k]);
}

function maxJump(stones) {
    const last = stones[stones.length - 1];
    const middle = stones.length - 2; // the stones between the first and the last
    let best = last - stones[0]; // no jump can be longer
    // Each bit of `split` sends one middle stone to the trip out (1) or the trip back (0).
    for (let split = 0; split < 2 ** middle; split++) {
        const out = [stones[0]];
        const back = [stones[0]];
        for (let i = 0; i < middle; i++) {
            if (Math.floor(split / 2 ** i) % 2 === 1) {
                out.push(stones[i + 1]);
            } else {
                back.push(stones[i + 1]);
            }
        }
        out.push(last);
        back.push(last);
        const outJumps = jumpLengths(out);
        const backJumps = jumpLengths(back);
        const cost = Math.max(...outJumps, ...backJumps);
        best = Math.min(best, cost);
    }
    return best;
}
