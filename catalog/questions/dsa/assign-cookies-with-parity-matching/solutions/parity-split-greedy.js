/**
 * @param {number[]} g
 * @param {number[]} s
 * @return {number}
 */
function maxMatched(g, s) {
    const needs = [...g].sort((a, b) => a - b);
    const sizes = [...s].sort((a, b) => a - b);

    // Place 0 holds the even ones, place 1 the odd ones, each from smallest to largest.
    const kids = [[], []];
    const cookies = [[], []];
    for (const need of needs) kids[need % 2].push(need);
    for (const size of sizes) cookies[size % 2].push(size);

    const fed = [0, 0];
    for (const parity of [0, 1]) {
        for (const size of cookies[parity]) {
            if (fed[parity] === kids[parity].length) break; // every child in this group has a cookie
            const need = kids[parity][fed[parity]]; // the waiting child who needs least
            if (size >= need) fed[parity]++;
        }
    }
    return fed[0] + fed[1];
}
