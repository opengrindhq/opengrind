function countValidSelections(nums) {
    const n = nums.length;
    let count = 0;
    for (let start = 0; start < n; start++) {
        if (nums[start] !== 0) continue;
        for (const direction of [1, -1]) {
            const work = nums.slice();
            let curr = start;
            let step = direction;
            while (0 <= curr && curr < n) {
                if (work[curr] === 0) {
                    curr += step;
                } else {
                    work[curr] -= 1;
                    step = -step;
                    curr += step;
                }
            }
            if (work.every((x) => x === 0)) count += 1;
        }
    }
    return count;
}
