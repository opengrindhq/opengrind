function minCostTraversal(a, b, aToB, bToA) {
    let bestA = a[0], bestB = b[0];
    for (let i = 1; i < a.length; i++) {
        const newA = Math.min(bestA, bestB + bToA) + a[i];
        const newB = Math.min(bestB, bestA + aToB) + b[i];
        bestA = newA;
        bestB = newB;
    }
    return Math.min(bestA, bestB);
}
