function countHouses(n) {
    function build(left, below) {
        // The next row must be narrower than the one below, and must not cost more than the cards left.
        const widest = Math.min(below - 1, Math.floor((left + 1) / 3));
        if (left === 0) return 1;
        let houses = 0;
        for (let t = widest; t >= 1; t--) {
            const cost = 3 * t - 1;
            houses += build(left - cost, t);
        }
        return houses;
    }

    const total = build(n, n + 1); // nothing is under the bottom row, so its width is limited only by n
    return total;
}
