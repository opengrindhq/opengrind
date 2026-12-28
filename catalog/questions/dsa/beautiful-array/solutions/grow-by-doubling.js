/**
 * @param {number} n
 * @return {number[]}
 */
function beautifulArray(n) {
    let arr = [1];
    while (arr.length < n) {
        // Both copies keep the order of arr, so neither has a number halfway between two others.
        const odds = arr.map(x => 2 * x - 1);
        const evens = arr.map(x => 2 * x);
        // Halfway between an odd and an even number is never whole, so the two blocks can sit side by side.
        arr = [...odds, ...evens].filter(v => v <= n);
    }
    return arr;
}
