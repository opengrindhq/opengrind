/**
 * @param {number[]} keys
 * @return {number[]}
 */
function buildHashTable(keys) {
    const m = keys.length;
    // -1 marks an empty slot; every key is non-negative, so it never clashes with a stored key.
    const table = new Array(m).fill(-1);
    for (const key of keys) {
        let i = key % m;
        while (table[i] !== -1) {
            i = (i + 1) % m;
        }
        table[i] = key;
    }
    return table;
}
