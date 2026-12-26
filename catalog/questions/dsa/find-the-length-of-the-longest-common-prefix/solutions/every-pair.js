function longestCommonPrefix(arr1, arr2) {
    let best = 0;
    for (const x of arr1) {
        for (const y of arr2) {
            const a = String(x), b = String(y);
            let length = 0;
            while (length < Math.min(a.length, b.length) && a[length] === b[length]) length++;
            best = Math.max(best, length);
        }
    }
    return best;
}
