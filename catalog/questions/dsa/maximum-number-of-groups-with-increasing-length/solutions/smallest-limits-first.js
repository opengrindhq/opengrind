/**
 * @param {number[]} usageLimits
 * @return {number}
 */
function maxIncreasingGroups(usageLimits) {
    const limits = [...usageLimits].sort((a, b) => a - b);
    let total = 0;
    let groups = 0;
    for (const limit of limits) {
        total += limit;
        if (total >= ((groups + 1) * (groups + 2)) / 2) groups++;
    }
    return groups;
}
