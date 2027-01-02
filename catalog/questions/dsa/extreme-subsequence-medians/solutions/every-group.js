function extremeMedians(nums, k) {
    const n = nums.length;
    const slot = Math.floor((k - 1) / 2); // where the median sits in a sorted group, counting from 0
    const picked = []; // positions in nums of the chosen numbers
    let largest = -1000000000;
    let smallest = 1000000000;

    function measure() {
        const group = picked.map((i) => nums[i]).sort((a, b) => a - b);
        const median = group[slot];
        largest = Math.max(largest, median);
        smallest = Math.min(smallest, median);
    }

    function choose(start) {
        if (picked.length === k) {
            measure();
            return;
        }
        const need = k - picked.length;
        for (let i = start; i <= n - need; i++) { // leave enough numbers to finish the group
            picked.push(i);
            choose(i + 1);
            picked.pop();
        }
    }

    choose(0);
    return [largest, smallest];
}
