function leastGreaterElement(arr) {
    const seen = [];
    const result = new Array(arr.length).fill(-1);
    for (let i = arr.length - 1; i >= 0; i--) {
        let place = 0, hi = seen.length;
        while (place < hi) {
            const mid = (place + hi) >> 1;
            if (seen[mid] <= arr[i]) place = mid + 1; else hi = mid;
        }
        if (place < seen.length) result[i] = seen[place];
        seen.splice(place, 0, arr[i]);
    }
    return result;
}
