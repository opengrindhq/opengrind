/**
 * @param {string} s
 * @param {string} target
 * @return {boolean}
 */
function makeStringsEqual(s, target) {
    if (s === target) return true;
    const keeper = target.indexOf("1"); // this position must end as 1, so it can hold a 1 throughout
    const giver = s.indexOf("1");
    if (keeper < 0 || giver < 0) return false;

    const n = s.length;
    const bits = Array.from(s, Number);
    for (let step = 0; step < n; step++) {
        const at = (keeper + step) % n; // the keeper first, then round the rest
        const held = bits[at];
        const wanted = Number(target[at]);
        if (held === wanted) continue;
        const i = keeper;
        const j = at === keeper ? giver : at;
        [bits[i], bits[j]] = [bits[i] | bits[j], bits[i] ^ bits[j]];
    }
    return bits.join("") === target;
}
