function maxKIndexes(arr, k) {
    const distinct = new Set(arr);
    const ordered = [...distinct].sort((a, b) => b - a);
    const top = new Set(ordered.slice(0, k));
    const res = [];
    for (let i = 0; i < arr.length; i++) {
        const value = arr[i];
        if (top.has(value)) res.push(i);
    }
    return res;
}
