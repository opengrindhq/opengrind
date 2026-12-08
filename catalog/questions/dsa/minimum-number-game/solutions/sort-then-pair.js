function numberGame(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    const arr = [];
    for (let i = 0; i < ordered.length; i += 2) {
        arr.push(ordered[i + 1], ordered[i]);
    }
    return arr;
}
