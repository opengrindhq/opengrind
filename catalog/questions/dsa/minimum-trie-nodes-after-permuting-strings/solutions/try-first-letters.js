function minTrieNodes(words) {
    const memo = new Map();

    function best(state) {
        if (state.length === 0) return 0;
        const key = state.join(',');
        if (memo.has(key)) return memo.get(key);
        const n = state.length;
        const choices = state.map(w => [...new Set(w)].sort());
        const pick = new Array(n).fill(0);
        let result = Infinity;
        while (true) {
            const groups = new Map();
            for (let i = 0; i < n; i++) {
                const c = choices[i][pick[i]];
                const rest = state[i].replace(c, '');
                if (!groups.has(c)) groups.set(c, []);
                if (rest.length > 0) groups.get(c).push(rest);
            }
            let total = 0;
            for (const members of groups.values()) {
                members.sort();
                total += 1 + best(members);
            }
            result = Math.min(result, total);
            let k = n - 1;
            while (k >= 0) {
                pick[k]++;
                if (pick[k] < choices[k].length) break;
                pick[k] = 0;
                k--;
            }
            if (k < 0) break;
        }
        memo.set(key, result);
        return result;
    }

    const state = words.map(w => w.split('').sort().join('')).sort();
    return 1 + best(state);
}
