function minSmoke(colors) {
    const sum = (from, to) => {
        let s = 0;
        for (let p = from; p <= to; p++) s += colors[p];
        return s;
    };

    // Least smoke to merge potions i through j into one.
    function smoke(i, j) {
        if (i === j) return 0;
        let cheapest = Infinity;
        for (let k = i; k < j; k++) {
            // The last merge comes after potion k. Each side is one potion by then.
            const before = smoke(i, k);
            const after = smoke(k + 1, j);
            const left = sum(i, k) % 100;
            const right = sum(k + 1, j) % 100;
            const merge = left * right;
            const total = before + after + merge;
            cheapest = Math.min(cheapest, total);
        }
        return cheapest;
    }

    const least = smoke(0, colors.length - 1);
    return least;
}
