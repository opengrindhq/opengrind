function nextGreaterFrequency(nums) {
    const freq = new Map();
    for (const x of nums) freq.set(x, (freq.get(x) || 0) + 1);
    const counts = nums.map((x) => freq.get(x)); // how often the value at each position appears
    const n = nums.length;
    const result = [];
    for (let i = 0; i < n; i++) {
        let answer = -1;
        for (let j = i + 1; j < n; j++) {
            if (counts[j] > counts[i]) {
                answer = nums[j];
                break;
            }
        }
        result.push(answer);
    }
    return result;
}
