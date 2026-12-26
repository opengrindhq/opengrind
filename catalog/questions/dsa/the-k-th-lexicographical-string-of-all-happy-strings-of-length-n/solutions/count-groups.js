/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getHappyString(n, k) {
    // Three choices for the first letter, then two at each later place.
    const total = 3 * 2 ** (n - 1);
    if (k > total) return "";
    let skip = k - 1;  // strings that come before the answer
    const result = [];
    let prev = "";
    for (let remaining = n - 1; remaining >= 0; remaining--) {
        const size = 2 ** remaining;  // strings under each letter allowed here
        const choices = [..."abc"].filter(c => c !== prev);  // all three at the first place, two after it
        const group = Math.floor(skip / size);  // whole blocks to pass
        skip %= size;  // what is left to skip inside the next block
        prev = choices[group];
        result.push(prev);
    }
    return result.join("");
}
