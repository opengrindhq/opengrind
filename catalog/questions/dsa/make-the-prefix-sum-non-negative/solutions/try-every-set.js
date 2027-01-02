function minOperations(nums) {
    // Try every set of negative numbers to move, smallest sets first. moved holds their indices.
    const negatives = [];
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] < 0) negatives.push(i);
    }

    // Is every running total 0 or more once the moved numbers are at the end?
    const moved = [];
    const works = () => {
        const kept = [];
        const sent = [];
        for (let i = 0; i < nums.length; i++) {
            // moved is in rising order, so the next one to match is at index sent.length.
            if (moved[sent.length] === i) sent.push(nums[i]);
            else kept.push(nums[i]);
        }
        const totals = [];
        let total = 0;
        for (const x of [...kept, ...sent]) {
            total += x;
            totals.push(total);
        }
        return totals.every((t) => t >= 0);
    };

    // Does any set work that adds `left` more numbers to moved, all from negatives[from] on?
    const anyWorks = (left, from) => {
        if (left === 0) return works();
        for (let k = from; k + left <= negatives.length; k++) {
            moved.push(negatives[k]);
            const found = anyWorks(left - 1, k + 1);
            moved.pop();
            if (found) return true;
        }
        return false;
    };

    for (let size = 0; size <= negatives.length; size++) {
        if (anyWorks(size, 0)) return size;
    }
    return negatives.length;
}
