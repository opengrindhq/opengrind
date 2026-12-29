/**
 * @param {number[]} possible
 * @return {number}
 */
function minimumLevels(possible) {
    const n = possible.length;
    for (let played = 1; played < n; played++) {
        // Alice plays levels 0 to played - 1.
        let alice = 0;
        for (let i = 0; i < played; i++) {
            alice += possible[i] === 1 ? 1 : -1;
        }
        // Bob plays the rest.
        let bob = 0;
        for (let j = played; j < n; j++) {
            bob += possible[j] === 1 ? 1 : -1;
        }
        if (alice > bob) return played;
    }
    return -1;
}
