/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} x
 * @return {number[]}
 */
function findXSum(nums, k, x) {
    const n = nums.length;
    const values = Array.from(new Set(nums)).sort((a, b) => a - b);
    const m = values.length;
    const indexOf = new Map();
    values.forEach((v, i) => indexOf.set(v, i));
    const ids = nums.map((v) => indexOf.get(v));

    // Pass 1: every (count, value) pair a value takes as the window slides. The key count * m + id sorts by
    // count, then by value, because ids follow the values.
    const cnt = new Array(m).fill(0);
    const keys = new Array(n);
    for (let i = 0; i < n; i++) {
        if (i >= k) cnt[ids[i - k]]--;
        cnt[ids[i]]++;
        keys[i] = cnt[ids[i]] * m + ids[i];
    }
    keys.sort((a, b) => a - b);
    const uniq = [];
    for (const key of keys) {
        if (uniq.length === 0 || uniq[uniq.length - 1] !== key) uniq.push(key);
    }
    const size = uniq.length;
    const rankOf = (c, v) => {
        const target = c * m + v;
        let lo = 0, hi = size - 1;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (uniq[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo + 1;
    };

    // Pass 2: a Fenwick tree over the ranks holds the live pairs: how many, and their count * value.
    const treeN = new Array(size + 1).fill(0);
    const treeS = new Array(size + 1).fill(0);
    const place = new Array(m).fill(0); // the rank of each value's live pair, 0 when it isn't in the window
    const change = (j, dn, ds) => {
        for (; j <= size; j += j & -j) {
            treeN[j] += dn;
            treeS[j] += ds;
        }
    };
    cnt.fill(0);
    let live = 0, total = 0;
    const setCount = (v, next) => {
        const old = cnt[v];
        if (old) {
            change(place[v], -1, -old * values[v]);
            live--;
            total -= old * values[v];
        }
        cnt[v] = next;
        place[v] = next ? rankOf(next, v) : 0;
        if (next) {
            change(place[v], 1, next * values[v]);
            live++;
            total += next * values[v];
        }
    };
    let top = 1; // the biggest power of two that is at most size
    while (top * 2 <= size) top *= 2;
    const result = [];
    for (let i = 0; i < n; i++) {
        if (i >= k) {
            const gone = ids[i - k];
            setCount(gone, cnt[gone] - 1);
        }
        const came = ids[i];
        setCount(came, cnt[came] + 1);
        if (i < k - 1) continue;
        const drop = live - x;
        if (drop <= 0) {
            result.push(total);
            continue;
        }
        // Walk down the tree to add up the lowest `drop` live pairs.
        let pos = 0, left = drop, acc = 0;
        for (let step = top; step > 0; step >>= 1) {
            const nxt = pos + step;
            if (nxt <= size && treeN[nxt] <= left) {
                pos = nxt;
                left -= treeN[nxt];
                acc += treeS[nxt];
            }
        }
        result.push(total - acc);
    }
    return result;
}
