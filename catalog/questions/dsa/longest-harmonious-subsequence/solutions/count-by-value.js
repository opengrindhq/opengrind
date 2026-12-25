/**
 * @param {number[]} nums
 * @return {number}
 */
function findLHS(nums) {
    const counts = new Map();
    for (const x of nums) {
        const copies = (counts.get(x) || 0) + 1;
        counts.set(x, copies);
    }
    let best = 0;
    for (const [value, copies] of counts) {
        const partner = value + 1;
        let length = 0;
        if (counts.has(partner)) {
            const partnerCopies = counts.get(partner);
            length = copies + partnerCopies;
        }
        best = Math.max(best, length);
    }
    return best;
}
