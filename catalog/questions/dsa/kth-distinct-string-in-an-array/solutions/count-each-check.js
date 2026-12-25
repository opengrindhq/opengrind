/**
 * @param {string[]} arr
 * @param {number} k
 * @return {string}
 */
function kthDistinct(arr, k) {
    let found = 0;
    for (const word of arr) {
        let copies = 0;
        for (const other of arr) { // reads the whole array
            if (other === word) {
                copies++;
            }
        }
        if (copies === 1) {
            found++;
            if (found === k) {
                return word;
            }
        }
    }
    return "";
}
