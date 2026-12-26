/**
 * @param {number} a
 * @param {number[]} b
 * @return {number}
 */
function superPow(a, b) {
    const exponent = BigInt(b.join(""));
    let result = 1;
    for (let used = 0n; used < exponent; used++) {
        const product = result * a;
        result = product % 1337; // keep only what is left after the whole 1337s
    }
    return result;
}
