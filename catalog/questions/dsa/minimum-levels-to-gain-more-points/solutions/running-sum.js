/**
 * @param {number[]} possible
 * @return {number}
 */
function minimumLevels(possible) {
    const n = possible.length;
    let total = 0;
    for (const x of possible) {
        total += x === 1 ? 1 : -1;
    }
    let alice = 0;
    // Alice plays at most n - 1 levels, so Bob always has one left.
    for (let played = 1; played < n; played++) {
        const point = possible[played - 1] === 1 ? 1 : -1;
        alice += point;
        // The two scores always add up to total.
        const bob = total - alice;
        if (alice > bob) return played;
    }
    return -1;
}
