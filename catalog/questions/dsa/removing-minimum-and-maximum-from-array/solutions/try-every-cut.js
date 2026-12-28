function minimumDeletions(nums) {
    const n = nums.length;
    const low = Math.min(...nums);
    const high = Math.max(...nums);
    let best = n;
    for (let front = 0; front <= n; front++) {
        const works = []; // with this front cut, the back cuts that clear both values
        for (let back = 0; back <= n - front; back++) {
            const removed = [...nums.slice(0, front), ...nums.slice(n - back)];
            if (removed.includes(low) && removed.includes(high)) {
                works.push(back);
                best = Math.min(best, front + back);
            }
        }
    }
    return best;
}
