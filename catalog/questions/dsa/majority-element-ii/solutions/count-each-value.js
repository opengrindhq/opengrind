function majorityElement(nums) {
    const n = nums.length;
    const result = [];
    for (const value of new Set(nums)) {
        let count = 0; // reads the whole list
        for (const other of nums) {
            if (other === value) count++;
        }
        const tripled = 3 * count;
        if (tripled > n) result.push(value);
    }
    return result;
}
