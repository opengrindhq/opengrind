/**
 * @param {number[]} groupSizes
 * @return {number[][]}
 */
function groupThePeople(groupSizes) {
    const n = groupSizes.length;
    const placed = new Array(n).fill(false);
    const groups = [];
    for (let i = 0; i < n; i++) {
        if (placed[i]) continue;
        const size = groupSizes[i];
        const group = [i];
        placed[i] = true;
        for (let j = i + 1; j < n; j++) {
            if (group.length === size) break;
            if (!placed[j] && groupSizes[j] === size) {
                placed[j] = true;
                group.push(j);
            }
        }
        groups.push(group);
    }
    return groups;
}
