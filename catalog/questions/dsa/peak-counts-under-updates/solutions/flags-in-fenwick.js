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
            answer.push(b - a < 2 ? 0 : prefix(b - 1) - prefix(a));
        } else {
            values[a] = b;
            for (let i = a - 1; i <= a + 1; i++) {
                if (i > 0 && i < n - 1) {
                    const now = isPeak(i) ? 1 : 0;
                    if (now !== flags[i]) {
                        add(i, now === 1 ? 1 : -1);
                        flags[i] = now;
                    }
                }
            }
        }
    }
    return answer;
}
