function checkPresence(arr, queries) {
    const out = [];
    for (const x of queries) {
        let lo = 0, hi = arr.length - 1, found = 0;
        while (lo <= hi) {
            const mid = Math.floor((lo + hi) / 2);
            if (arr[mid] === x) {
                found = 1;
                break;
            }
            if (arr[mid] < x) lo = mid + 1;
            else hi = mid - 1;
        }
        out.push(found);
    }
    return out;
}
