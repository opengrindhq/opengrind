/**
 * @param {string} s
 * @param {string} target
 * @return {number}
 */
function rearrangeCharacters(s, target) {
    const supply = new Map(); // how many of each letter s has
    for (const letter of s) supply.set(letter, (supply.get(letter) ?? 0) + 1);
    const need = new Map(); // how many of each letter one copy uses
    for (const letter of target) need.set(letter, (need.get(letter) ?? 0) + 1);

    let best = s.length; // never too low: each letter below can only lower it
    for (const wanted of need.keys()) {
        const have = supply.get(wanted) ?? 0;
        const limit = Math.floor(have / need.get(wanted)); // the copies this one letter is enough for
        best = Math.min(best, limit);
    }
    return best;
}
