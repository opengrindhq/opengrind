/**
 * @param {string} low
 * @param {string} high
 * @return {number}
 */
function countSteppingNumbers(low, high) {
    const MOD = 1000000007;
    let count = 0;
    for (let first = 1; first <= 9; first++) {
        const found = grow(String(first), low, high);
        count = (count + found) % MOD;
    }
    return count;
}

// How many stepping numbers in the range begin with number, itself included.
function grow(number, low, high) {
    if (isAbove(number, high)) {
        return 0; // adding digits only makes it larger
    }
    let found = isAbove(low, number) ? 0 : 1;
    const last = number.charCodeAt(number.length - 1) - 48;
    if (last > 0) {
        found += grow(number + (last - 1), low, high);
    }
    if (last < 9) {
        found += grow(number + (last + 1), low, high);
    }
    return found;
}

// Neither has a leading zero, so the longer one is larger.
function isAbove(a, b) {
    if (a.length !== b.length) {
        return a.length > b.length;
    }
    return a > b;
}
