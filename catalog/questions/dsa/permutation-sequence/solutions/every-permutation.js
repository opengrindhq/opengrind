/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getPermutation(n, k) {
    const everything = [];
    const used = new Array(n + 1).fill(false);

    function build(text) {
        if (text.length === n) {
            everything.push(text);
            return;
        }
        // Smallest unused digit first, so the list comes out in order.
        for (let digit = 1; digit <= n; digit++) {
            if (used[digit]) continue;
            used[digit] = true;
            build(text + digit);
            used[digit] = false;
        }
    }

    build("");
    return everything[k - 1];
}
