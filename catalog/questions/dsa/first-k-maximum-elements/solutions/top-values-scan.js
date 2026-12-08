function maxKIndexes(arr, k) {
    const distinct = [...new Set(arr)].sort((a, b) => b - a);
    const top = new Set(distinct.slice(0, k));
    const res = [];
    for (let i = 0; i < arr.length; i++) {
        if (top.has(arr[i])) res.push(i);
    }
    return res;
}
