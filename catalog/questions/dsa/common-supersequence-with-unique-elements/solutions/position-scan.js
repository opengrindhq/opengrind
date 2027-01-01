function hasCommonSupersequence(arr1, arr2) {
    const pos = new Map();
    arr2.forEach((v, i) => pos.set(v, i));
    let last = -1;
    for (const v of arr1) {
        const p = pos.has(v) ? pos.get(v) : -1;
        if (p < 0) continue; // not in arr2, so it can't clash
        // Every shared number so far sits at last or before it.
        if (p < last) return false;
        last = p;
    }
    return true;
}
