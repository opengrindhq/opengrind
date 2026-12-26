/**
 * @param {number[]} derived
 * @return {boolean}
 */
function doesValidArrayExist(derived) {
    const n = derived.length;
    const bits = new Array(n).fill(0);
    while (true) {
        // What this original gives. The last bit is paired with the first.
        const made = bits.map((bit, i) => bit ^ bits[(i + 1) % n]);
        if (made.every((value, i) => value === derived[i])) return true;
        // Move to the next original, counting up in binary.
        let last = n - 1;
        while (last >= 0 && bits[last] === 1) bits[last--] = 0;
        if (last < 0) return false;
        bits[last] = 1;
    }
}
