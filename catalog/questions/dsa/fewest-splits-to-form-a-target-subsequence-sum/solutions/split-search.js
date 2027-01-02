function minOperations(nums, target) {
    let total = 0;
    for (const v of nums) total += v;
    if (total < target) return -1;
    const first = [...nums].sort((a, b) => b - a);
    const lists = [first]; // every list reached
    const used = [0]; // how many splits each one took
    const seen = new Set([first.join(",")]);
    for (let at = 0; at < lists.length; at++) {
        const numbers = lists[at];
        const splits = used[at];
        // Biggest first, take whatever fits. With powers of two this finds the sum if there is one.
        let short = target;
        for (const v of numbers) {
            if (v <= short) short -= v;
        }
        if (short === 0) return splits;
        for (let i = 0; i < numbers.length; i++) {
            const v = numbers[i];
            if (v > 1 && (i + 1 === numbers.length || numbers[i + 1] !== v)) {
                // Halving the last copy of a size keeps the list in order.
                const half = Math.floor(v / 2);
                const after = [...numbers.slice(0, i), half, half, ...numbers.slice(i + 1)];
                const key = after.join(",");
                if (!seen.has(key)) {
                    seen.add(key);
                    lists.push(after);
                    used.push(splits + 1);
                }
            }
        }
    }
    return -1;
}
