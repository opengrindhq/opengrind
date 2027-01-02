/**
 * @param {number[]} a
 * @param {number} x
 * @return {number}
 */
function maxEqualLength(a, x) {
    const maxes = [];  // positions whose values fall from front to back
    let head = 0;  // the front of maxes: everything before it has left
    let left = 0, total = 0, best = 0;
    for (let right = 0; right < a.length; right++) {
        const value = a[right];
        total += value;
        // No larger than value, and it leaves sooner.
        while (maxes.length > head && a[maxes[maxes.length - 1]] <= value) maxes.pop();
        maxes.push(right);
        let size = right - left + 1;
        let high = a[maxes[head]];
        // Raising every element in the window to its largest costs this much.
        let cost = size * high - total;
        while (cost > x) {
            total -= a[left];
            if (maxes[head] === left) head++;
            left++;
            size--;
            high = a[maxes[head]];
            cost = size * high - total;
        }
        best = Math.max(best, size);
    }
    return best;
}
