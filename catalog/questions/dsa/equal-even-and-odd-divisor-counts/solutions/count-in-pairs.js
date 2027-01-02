function splitTeamsEqually(numbers) {
    const result = [];
    for (const n of numbers) {
        const even = [];
        const odd = [];
        for (let low = 1; low * low <= n; low++) {
            const remainder = n % low;
            if (remainder === 0) {
                const high = n / low;
                // A square's root is its own partner, so it goes in once.
                const pair = low === high ? [low] : [low, high];
                for (const d of pair) {
                    if (d % 2 === 0) {
                        even.push(d);
                    } else {
                        odd.push(d);
                    }
                }
            }
        }
        result.push(even.length === odd.length);
    }
    return result;
}
