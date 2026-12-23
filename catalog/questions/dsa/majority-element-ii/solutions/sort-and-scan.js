function majorityElement(nums) {
    const n = nums.length;
    const ordered = [...nums].sort((a, b) => a - b);
    const result = [];
    let start = 0;
    while (start < n) {
        const value = ordered[start];
        let end = start;
        while (end < n && ordered[end] === value) end++;
        const count = end - start; // the length of this run
        const tripled = 3 * count;
        if (tripled > n) result.push(value);
        start = end;
    }
    return result;
}
