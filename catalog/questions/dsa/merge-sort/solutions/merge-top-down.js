function mergeSort(nums) {
    const result = nums.slice();
    sortRange(result, new Array(nums.length), 0, nums.length);
    return result;
}

function sortRange(a, buffer, lo, hi) {
    if (hi - lo <= 1) {
        return;
    }
    const mid = Math.floor((lo + hi) / 2);
    sortRange(a, buffer, lo, mid);
    sortRange(a, buffer, mid, hi);
    let i = lo, j = mid, k = lo;
    while (i < mid && j < hi) {
        const frontLeft = a[i];
        const frontRight = a[j];
        // On ties the left value goes first.
        if (frontLeft <= frontRight) {
            buffer[k++] = frontLeft;
            i++;
        } else {
            buffer[k++] = frontRight;
            j++;
        }
    }
    while (i < mid) {
        buffer[k++] = a[i++];
    }
    while (j < hi) {
        buffer[k++] = a[j++];
    }
    for (let t = lo; t < hi; t++) {
        a[t] = buffer[t];
    }
}
