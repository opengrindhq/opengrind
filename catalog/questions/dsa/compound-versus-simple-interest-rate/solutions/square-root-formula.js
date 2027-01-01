function findRate(principal, difference) {
    // Cut the principal into 10,000 equal parts. The difference is rate * rate of them.
    const parts = difference * 10000 / principal;
    return Math.round(Math.sqrt(parts));
}
