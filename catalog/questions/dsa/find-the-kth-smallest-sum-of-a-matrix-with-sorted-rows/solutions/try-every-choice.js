function kthSmallest(mat, k) {
    const m = mat.length;
    const choice = new Array(m).fill(0); // the position picked in each row
    const kept = []; // the smallest sums so far, a heap with the largest on top
    const push = (total) => {
        kept.push(total);
        let c = kept.length - 1;
        while (c > 0) {
            const p = (c - 1) >> 1;
            if (kept[p] >= kept[c]) break;
            [kept[p], kept[c]] = [kept[c], kept[p]];
            c = p;
        }
    };
    const dropLargest = () => {
        const last = kept.pop();
        if (kept.length === 0) return;
        kept[0] = last;
        let p = 0;
        for (;;) {
            const l = 2 * p + 1, r = l + 1;
            let big = p;
            if (l < kept.length && kept[l] > kept[big]) big = l;
            if (r < kept.length && kept[r] > kept[big]) big = r;
            if (big === p) return;
            [kept[p], kept[big]] = [kept[big], kept[p]];
            p = big;
        }
    };
    let largest = 0;
    while (true) {
        let total = 0;
        for (let r = 0; r < m; r++) total += mat[r][choice[r]];
        push(total);
        if (kept.length > k) dropLargest(); // one too many
        largest = kept[0];

        // Move to the next choice: the last row changes fastest.
        let r = m - 1;
        while (r >= 0 && choice[r] === mat[r].length - 1) choice[r--] = 0;
        if (r < 0) return largest;
        choice[r]++;
    }
}
