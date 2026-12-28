function sumImbalanceNumbers(nums) {
    const n = nums.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            const ordered = nums.slice(start, end + 1).sort((a, b) => a - b);
            let gaps = 0;
            for (let i = 1; i < ordered.length; i++) {
                const jump = ordered[i] - ordered[i - 1];
                if (jump > 1) gaps++;
            }
            total += gaps;
        }
    }
    return total;
}
