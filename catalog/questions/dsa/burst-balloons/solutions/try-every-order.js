function maxCoins(nums) {
    function solve(items) {
        if (items.length === 0) return 0;
        let top = 0;
        for (let i = 0; i < items.length; i++) {
            const balloon = items[i];
            const left = i > 0 ? items[i - 1] : 1;
            const right = i + 1 < items.length ? items[i + 1] : 1;
            const burst = left * balloon * right;
            const rest = [...items.slice(0, i), ...items.slice(i + 1)];
            const after = solve(rest);
            const total = burst + after;
            top = Math.max(top, total);
        }
        return top;
    }

    return solve(nums);
}
