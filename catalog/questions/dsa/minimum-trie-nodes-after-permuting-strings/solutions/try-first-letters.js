function minTrieNodes(words) {
    const memo = new Map();

    // The fewest nodes below one node. Each entry of state is the sorted letters
    // one word still has to place there.
    function best(state) {
        const key = state.join(' ');
        if (memo.has(key)) return memo.get(key);
        const n = state.length;
        const choices = state.map(w => [...new Set(w)].sort());
        const pick = new Array(n).fill(0);
        while (true) {
            const groups = new Map();
            for (let i = 0; i < n; i++) {
                const c = choices[i][pick[i]];
                const left = state[i].replace(c, '');
                if (!groups.has(c)) groups.set(c, []);
                if (left.length > 0) groups.get(c).push(left);
            }
            // One node for each group, and under it the best its leftovers can do.
            let total = 0;
            for (const rest of groups.values()) {
                rest.sort();
                const below = rest.length === 0 ? 0 : best(rest);
                total += 1 + below;
            }
            const kept = memo.has(key) ? memo.get(key) : total;
            memo.set(key, Math.min(kept, total));
            let k = n - 1;
            while (k >= 0) {
                pick[k]++;
                if (pick[k] < choices[k].length) break;
                pick[k] = 0;
                k--;
            }
            if (k < 0) break;
        }
        return memo.get(key);
    }

    const state = words.map(w => w.split('').sort().join('')).sort();
    return 1 + best(state);
}
