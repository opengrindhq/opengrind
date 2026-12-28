function isGoodArray(nums) {
    const reached = [0];
    const seen = new Set([0]);
    for (const total of reached) {  // the list grows while we walk it
        if (total === 1) return true;
        for (const x of nums) {
            // Above 0, take one number away. Otherwise add one.
            const nxt = total > 0 ? total - x : total + x;
            if (!seen.has(nxt)) {
                seen.add(nxt);
                reached.push(nxt);
            }
        }
    }
    return false;
}
