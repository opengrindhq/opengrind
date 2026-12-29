function minCostTraversal(a, b, aToB, bToA) {
    // bestA is the cheapest total so far that ends on a; bestB the same for b.
    let bestA = a[0], bestB = b[0];
    for (let i = 1; i < a.length; i++) {
        // Work out all four ways in from the old totals, then replace them.
        const stayA = bestA, switchToA = bestB + bToA;
        const stayB = bestB, switchToB = bestA + aToB;
        bestA = Math.min(stayA, switchToA) + a[i];
        bestB = Math.min(stayB, switchToB) + b[i];
    }
    return Math.min(bestA, bestB);
}
