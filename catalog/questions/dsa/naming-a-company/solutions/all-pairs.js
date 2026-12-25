/**
 * @param {string[]} ideas
 * @return {number}
 */
function distinctNames(ideas) {
    // Try every ordered pair and check both swapped words against the list.
    const names = new Set(ideas);
    let count = 0;
    for (let i = 0; i < ideas.length; i++) {
        for (let j = 0; j < ideas.length; j++) {
            if (i === j) {
                continue;
            }
            const a = ideas[i];
            const b = ideas[j];
            const swappedA = b[0] + a.slice(1);
            const swappedB = a[0] + b.slice(1);
            if (!names.has(swappedA) && !names.has(swappedB)) {
                count++;
            }
        }
    }
    return count;
}
