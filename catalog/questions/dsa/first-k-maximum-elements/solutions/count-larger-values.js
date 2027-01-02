function maxKIndexes(arr, k) {
    const res = [];
    for (let i = 0; i < arr.length; i++) {
        const value = arr[i];
        const larger = new Set();
        for (const other of arr) {
            if (other > value) larger.add(other);
        }
        if (larger.size < k) res.push(i);
    }
    return res;
}
