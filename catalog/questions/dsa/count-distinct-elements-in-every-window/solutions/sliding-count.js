function distinctCounts(arr, k) {
    const counts = new Map();
    for (let i = 0; i < k; i++) counts.set(arr[i], (counts.get(arr[i]) || 0) + 1);
    const result = [counts.size];
    for (let i = k; i < arr.length; i++) {
        const left = counts.get(arr[i - k]) - 1;
        if (left === 0) counts.delete(arr[i - k]);
        else counts.set(arr[i - k], left);
        counts.set(arr[i], (counts.get(arr[i]) || 0) + 1);
        result.push(counts.size);
    }
    return result;
}
