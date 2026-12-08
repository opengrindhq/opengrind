/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getHappyString(n, k) {
    // Each first letter starts a group of 2^(n-1) valid strings.
    const total = 3 * 2 ** (n - 1);
    if (k > total) return "";
    let idx = k - 1;
    const block = 2 ** (n - 1);
    const first = "abc"[Math.floor(idx / block)];
    idx %= block;
    let result = first;
    let prev = first;
    for (let remaining = n - 2; remaining >= 0; remaining--) {
        // After the first letter, each position has two allowed letters, and 2^remaining strings under each.
        const size = 2 ** remaining;
        const choices = [..."abc"].filter(c => c !== prev);
        const next = choices[Math.floor(idx / size)];
        idx %= size;
        result += next;
        prev = next;
    }
    return result;
}
