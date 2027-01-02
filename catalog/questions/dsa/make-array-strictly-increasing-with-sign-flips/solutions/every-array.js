function minMoves(a) {
    const unreachable = Infinity;
    let fewest = unreachable;
    const B = new Array(a.length).fill(0);

    const rises = () => {
        for (let i = 1; i < B.length; i++) {
            if (B[i - 1] >= B[i]) return false;
        }
        return true;
    };

    const build = (i, moves) => {
        if (i === a.length) {
            const rising = rises();
            if (rising) fewest = Math.min(fewest, moves);
            return;
        }
        for (const [value, cost] of [[-a[i], 1], [0, 0], [a[i], 1]]) {
            B[i] = value;
            build(i + 1, moves + cost);
        }
    };

    build(0, 0);
    return fewest === unreachable ? -1 : fewest;
}
