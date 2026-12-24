function minMoves(input) {
    const nums = [...input];
    let moves = 0;
    let lowest = smallest(nums);
    let gaps = nums.map((x) => x - lowest); // how far each element is above the smallest
    let skip = firstLargest(gaps);
    while (gaps[skip] > 0) {
        for (let i = 0; i < nums.length; i++) {
            if (i !== skip) nums[i]++;
        }
        moves++;
        lowest = smallest(nums);
        gaps = nums.map((x) => x - lowest);
        skip = firstLargest(gaps);
    }
    return moves;
}

function smallest(values) {
    let best = values[0];
    for (const value of values) best = Math.min(best, value);
    return best;
}

function firstLargest(values) {
    let at = 0;
    for (let i = 1; i < values.length; i++) {
        if (values[i] > values[at]) at = i;
    }
    return at;
}
