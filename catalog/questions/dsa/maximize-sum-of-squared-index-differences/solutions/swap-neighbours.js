function maxSquaredIndexSum(x) {
    const order = [...x];
    let total = 0;
    for (let i = 0; i < order.length; i++) {
        const gap = order[i] - i;
        total += gap * gap;
    }
    let right = 1;
    while (right < order.length) {
        const left = right - 1;
        const first = order[left];
        const second = order[right];
        const diff = second - first;
        if (diff > 0) { // the larger value sits later: swap the two
            order[left] = second;
            order[right] = first;
            total += 2 * diff;
            right = Math.max(left, 1); // the pair before may now be wrong
        } else {
            right++;
        }
    }
    return total;
}
