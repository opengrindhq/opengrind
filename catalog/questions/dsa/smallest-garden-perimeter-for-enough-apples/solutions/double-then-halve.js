function minimumPerimeter(neededApples) {
    let low = 1, high = 1;
    let apples = 12;  // what a plot of half-width 1 holds
    while (apples < neededApples) {
        low = high + 1;  // high is too small, so the answer is above it
        high = 2 * high;
        apples = 2 * high * (high + 1) * (2 * high + 1);
    }
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        const held = 2 * mid * (mid + 1) * (2 * mid + 1);
        if (held >= neededApples) {
            high = mid;  // mid is enough, and it may be the smallest
        } else {
            low = mid + 1;
        }
    }
    return 8 * low;
}
