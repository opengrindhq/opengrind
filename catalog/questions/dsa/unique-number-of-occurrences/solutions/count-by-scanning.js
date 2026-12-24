/**
 * @param {number[]} arr
 * @return {boolean}
 */
function uniqueOccurrences(arr) {
    const distinct = new Set(arr);
    const counts = [];
    for (const value of distinct) {
        let count = 0;
        for (const other of arr) {  // reads the whole list
            if (other === value) {
                count++;
            }
        }
        counts.push(count);
    }
    return new Set(counts).size === counts.length;
}
