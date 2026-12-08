function countHillValley(nums) {
    const runs = [];
    for (const value of nums) {
        if (runs.length === 0 || runs[runs.length - 1] !== value) {
            runs.push(value);
        }
    }
    let count = 0;
    for (let i = 1; i + 1 < runs.length; i++) {
        const left = runs[i - 1], middle = runs[i], right = runs[i + 1];
        if ((middle > left && middle > right) || (middle < left && middle < right)) {
            count++;
        }
    }
    return count;
}
