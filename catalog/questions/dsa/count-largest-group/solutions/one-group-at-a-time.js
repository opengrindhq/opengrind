/**
 * @param {number} n
 * @return {number}
 */
function countLargestGroup(n) {
    const sizes = [];
    let placed = 0;
    let group = 0;
    while (placed < n) {
        group++;
        const members = [];
        for (let x = 1; x <= n; x++) {
            let total = 0;
            for (let rest = x; rest > 0; rest = Math.floor(rest / 10)) total += rest % 10;
            if (total === group) members.push(x);
        }
        const size = members.length;
        sizes.push(size);
        placed += size;
    }
    const largest = Math.max(...sizes);
    const count = sizes.filter((size) => size === largest).length;
    return count;
}
