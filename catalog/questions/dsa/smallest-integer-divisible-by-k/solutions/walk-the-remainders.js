function smallestRepunitDivByK(k) {
    // Only what is left over after dividing by k is kept, never the repunit itself.
    let rest = 0;
    for (let length = 1; length <= k; length++) {
        const total = rest * 10 + 1;
        rest = total % k;
        if (rest === 0) return length;
    }
    return -1;
}
