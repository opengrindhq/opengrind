function divideIntoIncreasing(nums, k) {
    const counts = new Map();
    let most = 0;
    let need = 0;
    for (const x of nums) {
        const c = (counts.get(x) || 0) + 1;
        counts.set(x, c);
        if (c > most) {
            most = c; // one more copy, one more subsequence
            need = most * k; // and k more places to fill
        }
    }
    return need <= nums.length ? "YES" : "NO";
}
