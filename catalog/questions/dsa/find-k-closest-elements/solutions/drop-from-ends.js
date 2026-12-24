function findClosestElements(arr, k, x) {
    let left = 0, right = arr.length - 1;
    while (right - left + 1 > k) {
        const first = arr[left], last = arr[right];
        const firstGap = Math.abs(first - x);
        const lastGap = Math.abs(last - x);
        // The farther end value goes. On a tie the larger one, at the right end, goes.
        if (firstGap > lastGap) {
            left++;
        } else {
            right--;
        }
    }
    return arr.slice(left, right + 1);
}
