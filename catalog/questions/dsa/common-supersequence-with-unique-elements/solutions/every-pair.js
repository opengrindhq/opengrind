function hasCommonSupersequence(arr1, arr2) {
    const pos = new Map();
    arr2.forEach((v, i) => pos.set(v, i));
    for (let i = 0; i < arr1.length; i++) {
        const a = arr1[i];
        const pa = pos.has(a) ? pos.get(a) : -1;
        if (pa < 0) continue; // arr2 says nothing about a number it doesn't hold
        for (let j = i + 1; j < arr1.length; j++) {
            const b = arr1[j];
            const pb = pos.has(b) ? pos.get(b) : -1;
            // a comes before b in arr1, so it must in arr2 too.
            if (pb >= 0 && pb < pa) return false;
        }
    }
    return true;
}
