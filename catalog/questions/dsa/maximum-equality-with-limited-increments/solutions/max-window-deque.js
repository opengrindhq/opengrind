/**
 * @param {number[]} a
 * @param {number} x
 * @return {number}
 */
function maxEqualLength(a, x) {
    const maxes = [];
    let head = 0;
    let total = 0, best = 0, left = 0;
    for (let right = 0; right < a.length; right++) {
        total += a[right];
        while (maxes.length > head && a[maxes[maxes.length - 1]] <= a[right]) maxes.pop();
        maxes.push(right);
        while ((right - left + 1) * a[maxes[head]] - total > x) {
            total -= a[left];
            if (maxes[head] === left) head++;
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
