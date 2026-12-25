/**
 * @param {number[]} colors
 * @param {number} k
 * @return {number}
 */
function numberOfAlternatingGroups(colors, k) {
    const n = colors.length;
    let count = 0;
    for (let start = 0; start < n; start++) {
        let alternates = true;
        // A group of k tiles has k - 1 neighbour pairs.
        for (let t = 0; t < k - 1; t++) {
            const tile = (start + t) % n;
            const after = (start + t + 1) % n;
            if (colors[tile] === colors[after]) {
                alternates = false;
                break;
            }
        }
        if (alternates) {
            count++;
        }
    }
    return count;
}
