function distinctCounts(arr, k) {
    const counts = new Map(); // each value in the window -> how many copies are inside
    for (let i = 0; i < k; i++) {
        const joining = arr[i];
        counts.set(joining, (counts.get(joining) || 0) + 1);
    }
    const result = [counts.size];
    for (let i = k; i < arr.length; i++) {
        const leaving = arr[i - k];
        counts.set(leaving, counts.get(leaving) - 1);
        if (counts.get(leaving) === 0) counts.delete(leaving); // the last copy left
        const joining = arr[i];
        counts.set(joining, (counts.get(joining) || 0) + 1);
        result.push(counts.size);
    }
    return result;
}
