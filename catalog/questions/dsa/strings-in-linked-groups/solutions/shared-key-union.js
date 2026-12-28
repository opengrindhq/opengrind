function groupStrings(words) {
    const n = words.length;
    const parent = Array.from({length: n}, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const owner = new Map();  // key (a letter set as a bitmask) -> the first word seen with that key
    for (let i = 0; i < n; i++) {
        let mask = 0;
        for (const ch of words[i]) mask |= 1 << (ch.charCodeAt(0) - 97);
        const keys = [mask];
        for (let b = 0; b < 26; b++) if ((mask >> b) & 1) keys.push(mask & ~(1 << b));
        for (const key of keys) {
            if (owner.has(key)) {
                const first = owner.get(key);
                const rootI = find(i);
                const rootFirst = find(first);
                const apart = rootI !== rootFirst;
                if (apart) parent[rootI] = rootFirst;  // two groups become one
            } else {
                owner.set(key, i);
            }
        }
    }
    const sizes = new Map();
    for (let i = 0; i < n; i++) {
        const root = find(i);
        sizes.set(root, (sizes.get(root) || 0) + 1);
    }
    const largest = [...sizes.values()].reduce((a, b) => Math.max(a, b), 0);
    return [sizes.size, largest];
}
