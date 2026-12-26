function numberGame(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    const arr = [];
    for (let i = 0; i < ordered.length; i += 2) {
        const alice = ordered[i];
        const bob = ordered[i + 1];
        arr.push(bob, alice);
    }
    return arr;
}
