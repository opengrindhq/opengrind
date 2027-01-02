/**
 * @param {number[][]} queries
 * @param {number} k
 * @return {number[]}
 */
function resultsArray(queries, k) {
    // A max-heap of the k nearest distances so far: the farthest on top.
    const kept = [];
    const push = (value) => {
        kept.push(value);
        let i = kept.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (kept[parent] >= kept[i]) break;
            [kept[parent], kept[i]] = [kept[i], kept[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = kept[0];
        const last = kept.pop();
        if (kept.length > 0) {
            kept[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1, right = left + 1;
                let largest = i;
                if (left < kept.length && kept[left] > kept[largest]) largest = left;
                if (right < kept.length && kept[right] > kept[largest]) largest = right;
                if (largest === i) break;
                [kept[largest], kept[i]] = [kept[i], kept[largest]];
                i = largest;
            }
        }
        return top;
    };
    const out = [];
    for (const [x, y] of queries) {
        const distance = Math.abs(x) + Math.abs(y);
        push(distance);
        if (kept.length > k) pop();  // one too many, so the farthest leaves
        const answer = kept.length === k ? kept[0] : -1;
        out.push(answer);
    }
    return out;
}
