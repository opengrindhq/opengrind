/**
 * @param {number[]} arr
 * @return {number}
 */
function trimMean(arr) {
    const ordered = [...arr].sort((a, b) => a - b);
    const n = arr.length;
    const cut = Math.floor(n / 20);
    let sum = 0;
    for (let i = cut; i < n - cut; i++) {
        sum += ordered[i];
    }
    return sum / (n - 2 * cut);
}
