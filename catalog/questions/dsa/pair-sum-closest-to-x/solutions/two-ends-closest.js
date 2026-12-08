function closestPairSum(arr, x) {
    let left = 0, right = arr.length - 1;
    let best = null;
    let bestGap = Infinity;
    while (left < right) {
        const total = arr[left] + arr[right];
        const gap = Math.abs(total - x);
        if (gap < bestGap) {
            bestGap = gap;
            best = [arr[left], arr[right]];
        }
        if (total < x) {
            left++;
        } else if (total > x) {
            right--;
        } else {
            break;
        }
    }
    return best;
}
