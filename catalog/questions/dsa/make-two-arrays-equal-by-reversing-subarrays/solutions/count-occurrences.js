/**
 * @param {number[]} target
 * @param {number[]} arr
 * @return {boolean}
 */
function canBeEqual(target, arr) {
    const balance = new Map();
    for (const value of target) balance.set(value, (balance.get(value) || 0) + 1);
    for (const value of arr) balance.set(value, (balance.get(value) || 0) - 1);
    for (const count of balance.values()) {
        if (count !== 0) return false;
    }
    return true;
}
