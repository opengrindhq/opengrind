function findMinMoves(machines) {
    const n = machines.length;
    let total = 0;
    for (const count of machines) total += count;
    if (total % n !== 0) return -1;
    const share = total / n;

    // What each machine has to pass to its left and to its right.
    const toLeft = new Array(n).fill(0);
    const toRight = new Array(n).fill(0);
    let have = 0;
    for (let gap = 0; gap < n - 1; gap++) {
        have += machines[gap]; // held by all the machines left of this gap
        const want = share * (gap + 1); // what those machines must end with
        const cross = Math.abs(have - want);
        if (have > want) toRight[gap] = cross;
        else toLeft[gap + 1] = cross;
    }

    const largest = (values) => values.reduce((a, b) => Math.max(a, b), 0);
    const held = machines.slice();
    const toPass = held.map((_, i) => toLeft[i] + toRight[i]);
    let busiest = largest(toPass);
    let moves = 0;
    while (busiest > 0) {
        // Chosen before anything moves: a dress that arrives now can't be passed on until the next move.
        const givers = [];
        for (let i = 0; i < n; i++) {
            if (toPass[i] > 0 && held[i] > 0) givers.push(i);
        }
        for (const i of givers) {
            held[i]--;
            toPass[i]--;
            if (toRight[i] > 0) {
                toRight[i]--;
                held[i + 1]++;
            } else {
                toLeft[i]--;
                held[i - 1]++;
            }
        }
        busiest = largest(toPass);
        moves++;
    }
    return moves;
}
