/**
 * @param {number[]} arr
 * @return {number[]}
 */
function prevPermOpt1(arr) {
    const n = arr.length;
    let best = null;  // null until a smaller list is found
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const candidate = arr.slice();
            candidate[i] = arr[j];
            candidate[j] = arr[i];
            // Only a swap that puts a smaller value first makes the list smaller.
            if (arr[i] > arr[j]) {
                if (best === null || isLarger(candidate, best)) best = candidate;
            }
        }
    }
    return best !== null ? best : arr.slice();
}

// The first place where two lists differ decides which one is larger.
function isLarger(a, b) {
    for (let k = 0; k < a.length; k++) {
        if (a[k] !== b[k]) return a[k] > b[k];
    }
    return false;
}
