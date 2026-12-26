/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getSmallestString(n, k) {
    const result = [];
    let remaining = k;
    for (let position = 0; position < n; position++) {
        // The later letters can hold any total from left (all 'a') to most (all 'z').
        const left = n - position - 1;
        const most = 26 * left;
        // Take the smallest letter that leaves a total they can hold.
        for (let code = 1; code <= 26; code++) {
            const rest = remaining - code;
            if (left <= rest && rest <= most) {
                result.push(String.fromCharCode(96 + code));
                remaining = rest;
                break;
            }
        }
    }
    return result.join("");
}
