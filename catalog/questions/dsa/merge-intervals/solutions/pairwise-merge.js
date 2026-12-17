/**
 * @param {number[][]} intervals
 * @return {number[][]}
 */
function merge(intervals) {
    const groups = [...intervals];
    let changed = true;
    while (changed) {
        changed = false;
        for (let i = 0; i < groups.length && !changed; i++) {
            for (let j = i + 1; j < groups.length; j++) {
                const a = groups[i], b = groups[j];
                if (a[0] <= b[1] && b[0] <= a[1]) {
                    groups[i] = [Math.min(a[0], b[0]), Math.max(a[1], b[1])];
                    groups.splice(j, 1);
                    changed = true;
                    break;
                }
            }
        }
    }
    return groups.sort((a, b) => a[0] - b[0]);
}
