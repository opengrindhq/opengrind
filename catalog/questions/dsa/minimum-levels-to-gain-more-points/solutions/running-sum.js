/**
 * @param {number[]} possible
 * @return {number}
 */
function minimumLevels(possible) {
    const n = possible.length;
    const points = possible.map((x) => (x === 1 ? 1 : -1));
    const total = points.reduce((a, b) => a + b, 0);
    // Bob's score is total - alice, so Alice is ahead when 2 * alice > total.
    let alice = 0;
    for (let played = 1; played < n; played++) {
        alice += points[played - 1];
        if (2 * alice > total) return played;
    }
    return -1;
}
