function findMaxLength(nums) {
    const firstSeen = new Map([[0, -1]]); // total 0 comes before the list
    let balance = 0;
    let best = 0;
    for (let i = 0; i < nums.length; i++) {
        balance += nums[i] === 1 ? 1 : -1;
        let length = 0;
        if (firstSeen.has(balance)) {
            const before = firstSeen.get(balance);
            length = i - before; // the values after before, up to i, cancel out
        } else {
            firstSeen.set(balance, i); // only the first position, never a later one
        }
        best = Math.max(best, length);
    }
    return best;
}
