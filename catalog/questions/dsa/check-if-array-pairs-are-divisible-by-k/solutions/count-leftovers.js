/**
 * @param {number[]} arr
 * @param {number} k
 * @return {boolean}
 */
function canArrange(arr, k) {
    const count = new Array(k).fill(0);
    for (const x of arr) {
        const left = ((x % k) + k) % k; // from 0 to k - 1, for a negative x too
        count[left]++;
    }
    for (let r = 0; r < k; r++) {
        const partner = (k - r) % k;
        if (partner === r) {
            // This group can only pair with itself, so it must split evenly.
            if (count[r] % 2 !== 0) return false;
        } else if (count[r] !== count[partner]) {
            return false;
        }
    }
    return true;
}
