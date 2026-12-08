function hasCommonSupersequence(arr1, arr2) {
    const pos = new Map();
    arr2.forEach((v, i) => pos.set(v, i));
    let last = -1;
    for (const v of arr1) {
        if (!pos.has(v)) continue;
        const p = pos.get(v);
        if (p < last) return false;
        last = p;
    }
    return true;
}
