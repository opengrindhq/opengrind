function topEvents(times, names) {
    const counts = new Map();
    let left = 0;
    for (let right = 0; right < times.length; right++) {
        const name = names[right];
        counts.set(name, (counts.get(name) || 0) + 1);
        // Drop events that are not after the cutoff, so only the last minute is counted.
        const cutoff = times[right] - 60;
        while (times[left] <= cutoff) {
            const old = names[left];
            counts.set(old, counts.get(old) - 1);
            if (counts.get(old) === 0) counts.delete(old);
            left++;
        }
    }
    // Highest count first; a tie goes to the name that comes first.
    const ranked = [...counts.entries()].sort((a, b) => (b[1] - a[1]) || (a[0] < b[0] ? -1 : a[0] > b[0] ? 1 : 0));
    const result = [];
    for (const [top] of ranked.slice(0, 3)) {
        result.push(top);
    }
    return result;
}
