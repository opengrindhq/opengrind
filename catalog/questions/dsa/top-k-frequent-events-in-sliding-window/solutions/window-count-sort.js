function topEvents(times, names) {
    const counts = new Map();
    let left = 0;
    for (let right = 0; right < times.length; right++) {
        counts.set(names[right], (counts.get(names[right]) || 0) + 1);
        while (times[left] <= times[right] - 60) {
            const old = names[left];
            const c = counts.get(old) - 1;
            if (c === 0) counts.delete(old); else counts.set(old, c);
            left++;
        }
    }
    const ranked = [...counts.entries()].sort((a, b) => (b[1] - a[1]) || (a[0] < b[0] ? -1 : a[0] > b[0] ? 1 : 0));
    return ranked.slice(0, 3).map(e => e[0]);
}
