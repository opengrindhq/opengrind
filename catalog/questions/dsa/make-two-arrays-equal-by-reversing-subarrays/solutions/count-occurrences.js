/**
 * @param {number[]} target
 * @param {number[]} arr
 * @return {boolean}
 */
function canBeEqual(target, arr) {
    const balance = new Map();
    for (const value of target) {
        const count = (balance.get(value) || 0) + 1;
        balance.set(value, count);
    }
    for (const value of arr) {
        const count = (balance.get(value) || 0) - 1;
        balance.set(value, count);
    }
    for (const count of balance.values()) {
        if (count !== 0) return false;
    }
    return true;
}
