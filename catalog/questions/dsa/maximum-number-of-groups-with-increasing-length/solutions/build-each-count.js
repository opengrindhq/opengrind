/**
 * @param {number[]} usageLimits
 * @return {number}
 */
function maxIncreasingGroups(usageLimits) {
    let best = 0;
    for (let count = 1; count <= usageLimits.length; count++) {
        const left = [...usageLimits]; // uses each number still has
        const built = [];
        for (let size = count; size > 0; size--) { // the longest group first
            const ready = [];
            for (let number = 0; number < left.length; number++) {
                if (left[number] > 0) ready.push(number);
            }
            if (ready.length < size) break;
            ready.sort((a, b) => left[b] - left[a]); // most uses left first
            const group = ready.slice(0, size);
            for (const number of group) left[number]--;
            built.push(group);
        }
        if (built.length < count) break;
        best = count;
    }
    return best;
}
