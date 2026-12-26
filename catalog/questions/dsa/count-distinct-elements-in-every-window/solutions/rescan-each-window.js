function distinctCounts(arr, k) {
    const result = [];
    for (let start = 0; start < arr.length - k + 1; start++) {
        const seen = []; // one copy of each value in this window
        for (let i = start; i < start + k; i++) {
            const value = arr[i];
            if (!seen.includes(value)) seen.push(value);
        }
        result.push(seen.length);
    }
    return result;
}
