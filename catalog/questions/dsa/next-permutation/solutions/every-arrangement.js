function build(front, rest, made) {
    if (rest.length === 0) {
        made.push(front);
        return;
    }
    for (let k = 0; k < rest.length; k++) {
        build([...front, rest[k]], [...rest.slice(0, k), ...rest.slice(k + 1)], made);
    }
}

function larger(a, b) {
    for (let k = 0; k < a.length; k++) {
        if (a[k] !== b[k]) {
            return a[k] > b[k];
        }
    }
    return false;
}

function nextPermutation(nums) {
    const made = [];
    build([], nums, made);
    let best = null;
    for (const arrangement of made) {
        if (larger(arrangement, nums) && (best === null || larger(best, arrangement))) {
            best = arrangement;
        }
    }
    const answer = best !== null ? best : [...nums].sort((a, b) => a - b);
    for (let k = 0; k < nums.length; k++) {
        nums[k] = answer[k];
    }
}
