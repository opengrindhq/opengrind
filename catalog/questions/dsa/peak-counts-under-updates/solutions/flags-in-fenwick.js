function countOfPeaks(nums, queries) {
    const n = nums.length;
    const values = nums.slice();
    const flags = new Array(n).fill(0);
    const tree = new Array(n + 1).fill(0);

    const isPeak = (i) => values[i - 1] < values[i] && values[i] > values[i + 1];
    const add = (pos, delta) => {
        for (let i = pos + 1; i <= n; i += i & -i) {
            tree[i] += delta;
        }
    };
    const prefix = (pos) => {
        let total = 0;
        for (let i = pos + 1; i > 0; i -= i & -i) {
            total += tree[i];
        }
        return total;
    };

    for (let i = 1; i < n - 1; i++) {
        if (isPeak(i)) {
            flags[i] = 1;
            add(i, 1);
        }
    }

    const answer = [];
    for (const [kind, a, b] of queries) {
        if (kind === 1) {
            let count = 0;
            // With no index strictly inside the range, there is nothing to count.
            if (b - a >= 2) {
                const upToEnd = prefix(b - 1);
                const upToStart = prefix(a);
                count = upToEnd - upToStart;
            }
            answer.push(count);
        } else {
            values[a] = b;
            // Only the changed index and its two neighbours can change status.
            for (let i = a - 1; i <= a + 1; i++) {
                if (i > 0 && i < n - 1) {
                    const now = isPeak(i) ? 1 : 0;
                    const change = now - flags[i];
                    if (change !== 0) {
                        flags[i] = now;
                        add(i, change);
                    }
                }
            }
        }
    }
    return answer;
}
