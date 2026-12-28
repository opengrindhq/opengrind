function closestPairSum(arr, x) {
    let left = 0, right = arr.length - 1;
    let best = null;
    let bestGap = Infinity;
    while (left < right) {
        const low = arr[left], high = arr[right];  // the smallest and largest values still in play
        const total = low + high;
        const gap = Math.abs(total - x);
        if (gap < bestGap) {
            bestGap = gap;
            best = [low, high];
        }
        if (total < x) {
            left++;  // low with any other partner sums no higher
        } else if (total > x) {
            right--;  // high with any other partner sums no lower
        } else {
            break;  // a gap of 0 can't be beaten
        }
    }
    return best;
}
