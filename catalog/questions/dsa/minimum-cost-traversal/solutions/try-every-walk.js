function minCostTraversal(a, b, aToB, bToA) {
    const n = a.length;
    const picks = new Array(n).fill("");  // the array picked at each index of the walk being tried
    const paid = new Array(n).fill(0);    // that walk's total up to and including each index

    // The cheapest finished walk that begins with the picks made before index i.
    function walk(i) {
        if (i === n) {
            const total = paid[n - 1];
            return total;
        }
        const before = i > 0 ? paid[i - 1] : 0;
        const last = i > 0 ? picks[i - 1] : "";

        picks[i] = "a";
        paid[i] = before + a[i] + (last === "b" ? bToA : 0);
        const withA = walk(i + 1);

        picks[i] = "b";
        paid[i] = before + b[i] + (last === "a" ? aToB : 0);
        const withB = walk(i + 1);
        return Math.min(withA, withB);
    }

    const best = walk(0);
    return best;
}
