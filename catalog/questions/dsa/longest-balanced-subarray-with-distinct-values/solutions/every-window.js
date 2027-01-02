function longestBalanced(nums) {
    let best = 0;
    for (let start = 0; start < nums.length; start++) {
        const counts = [0, 0, 0];
        const seen = new Set();
        let longest = 0;
        let stop = start;
        while (stop < nums.length && !seen.has(nums[stop][1])) {
            const cat = nums[stop][0], val = nums[stop][1];
            seen.add(val);
            counts[cat]++;
            stop++;
            if (counts[0] === counts[1] && counts[1] === counts[2]) longest = stop - start;
        }
        best = Math.max(best, longest);
    }
    return best;
}
