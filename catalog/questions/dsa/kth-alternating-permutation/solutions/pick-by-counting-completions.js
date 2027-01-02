/**
 * @param {number} n
 * @param {number} k
 * @return {number[]}
 */
function kthAlternatingPermutation(n, k) {
    // Counts above CAP are capped; k never exceeds 10^15, so a capped count still compares correctly.
    const CAP = 2000000000000000;
    const fact = [1];
    for (let i = 1; i <= n; i++) fact.push(Math.min(CAP, fact[i - 1] * i));

    const arrangements = (odds, evens, startOdd) => {
        const length = odds + evens;
        if (length === 0) return 1;
        const first = startOdd ? odds : evens;
        const second = startOdd ? evens : odds;
        if (first !== Math.floor((length + 1) / 2) || second !== Math.floor(length / 2)) return 0;
        return Math.min(CAP, fact[odds] * fact[evens]);
    };

    let oddsLeft = Math.floor((n + 1) / 2), evensLeft = Math.floor(n / 2);
    const total = Math.min(CAP, arrangements(oddsLeft, evensLeft, true) + arrangements(oddsLeft, evensLeft, false));
    if (k > total) return [];

    const remaining = [];
    for (let x = 1; x <= n; x++) remaining.push(x);
    const result = [];
    let previous = -1;
    for (let position = 0; position < n; position++) {
        for (let idx = 0; idx < remaining.length; idx++) {
            const x = remaining[idx];
            const parity = x % 2;
            if (parity === previous) continue;
            // Put x here: these numbers are left, and the next one must have the other parity.
            const oddsAfter = oddsLeft - parity, evensAfter = evensLeft - (1 - parity);
            const count = arrangements(oddsAfter, evensAfter, parity === 0); // ways to finish after x
            if (k <= count) {
                result.push(x);
                remaining.splice(idx, 1);
                previous = parity;
                if (parity === 1) {
                    oddsLeft--;
                } else {
                    evensLeft--;
                }
                break;
            }
            k -= count; // pass every permutation that has x here
        }
    }
    return result;
}
