function countCollisions(directions) {
    // Leading L cars and trailing R cars leave the road without meeting anything, so trim them.
    let left = 0, right = directions.length;
    while (left < right && directions[left] === 'L') left++;
    while (right > left && directions[right - 1] === 'R') right--;
    // Every moving car left in the middle takes part in exactly one collision.
    let count = 0;
    for (let i = left; i < right; i++) {
        if (directions[i] !== 'S') count++;
    }
    return count;
}
