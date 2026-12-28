function distributeCandies(n, limit) {
    let count = 0;
    for (let first = 0; first <= n; first++) {
        const rest = n - first; // candies for the other two children
        for (let second = 0; second <= rest; second++) {
            const third = rest - second;
            if (first <= limit && second <= limit && third <= limit) {
                count++;
            }
        }
    }
    return count;
}
