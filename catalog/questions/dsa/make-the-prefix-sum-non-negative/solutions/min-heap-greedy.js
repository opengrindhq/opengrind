function minOperations(nums) {
    const negatives = [];
    // negatives is a min-heap: its smallest number is always at the front.
    const push = (v) => {
        negatives.push(v);
        let i = negatives.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (negatives[p] <= negatives[i]) break;
            [negatives[p], negatives[i]] = [negatives[i], negatives[p]];
            i = p;
        }
    };
    const pop = () => {
        const top = negatives[0];
        const last = negatives.pop();
        if (negatives.length > 0) {
            negatives[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let m = i;
                if (l < negatives.length && negatives[l] < negatives[m]) m = l;
                if (r < negatives.length && negatives[r] < negatives[m]) m = r;
                if (m === i) break;
                [negatives[m], negatives[i]] = [negatives[i], negatives[m]];
                i = m;
            }
        }
        return top;
    };
    let total = 0, count = 0;
    for (const x of nums) {
        total += x;
        if (x < 0) push(x);
        while (total < 0) {
            const lowest = pop(); // the most negative number passed so far
            total -= lowest;
            count++;
        }
    }
    return count;
}
