/**
 * @param {number[]} usageLimits
 * @return {number}
 */
function maxIncreasingGroups(usageLimits) {
    const limits = [...usageLimits].sort((a, b) => a - b);
    let total = 0; // uses seen so far
    let groups = 0;
    for (const limit of limits) {
        total += limit;
        const needed = ((groups + 1) * (groups + 2)) / 2; // uses in groups of 1, 2, ..., groups + 1
        if (total >= needed) groups++; // one number never adds more than one group
    }
    return groups;
}
