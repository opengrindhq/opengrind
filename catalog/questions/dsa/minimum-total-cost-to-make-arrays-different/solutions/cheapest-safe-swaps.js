/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function minimumTotalCost(nums1, nums2) {
    const n = nums1.length;
    // Every matching index has to change, so its index is paid. Count which value the matches hold.
    const counts = new Map();
    let total = 0;
    let matches = 0, common = 0, most = 0;
    for (let i = 0; i < n; i++) {
        const value = nums1[i];
        if (value === nums2[i]) {
            total += i;
            matches++;
            counts.set(value, (counts.get(value) || 0) + 1);
            if (counts.get(value) > most) {
                common = value;
                most = counts.get(value);
            }
        }
    }
    // Each match holding the common value needs a place for it. The other matches are such places.
    const others = matches - most;
    let needed = most - others;
    if (needed <= 0) return total;
    // A helper gives another value away and takes the common one, so neither row may hold it there.
    for (let j = 0; j < n; j++) {
        const value = nums1[j];
        if (value !== nums2[j] && value !== common && nums2[j] !== common) {
            total += j;
            needed--;
            if (needed === 0) return total;
        }
    }
    return -1;
}
