/**
 * @param {number[]} arr
 * @param {number} k
 * @return {boolean}
 */
function canArrange(arr, k) {
    const n = arr.length;
    const used = new Array(n).fill(false);
    for (let i = 0; i < n; i++) {
        let partner = -1;
        if (used[i]) continue;
        for (let j = i + 1; j < n; j++) {
            if (used[j]) continue;
            const total = arr[i] + arr[j];
            if (total % k === 0) {
                partner = j;
                break;
            }
        }
        if (partner < 0) return false;
        used[i] = true;
        used[partner] = true;
    }
    return true;
}
