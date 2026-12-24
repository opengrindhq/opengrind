function maxDistance(position, m) {
    const spots = [...position].sort((a, b) => a - b);
    let low = 1, high = spots[spots.length - 1] - spots[0];
    while (low < high) {
        const mid = low + Math.floor((high - low + 1) / 2);  // round up, so moving low onto mid always shrinks the range
        const balls = [spots[0]];
        for (let i = 1; i < spots.length && balls.length < m; i++) {
            const apart = spots[i] - balls[balls.length - 1];
            if (apart >= mid) balls.push(spots[i]);
        }
        if (balls.length === m) low = mid;  // mid fits, so every narrower gap does too
        else high = mid - 1;                // mid is too wide, so every wider gap is too
    }
    return low;
}
