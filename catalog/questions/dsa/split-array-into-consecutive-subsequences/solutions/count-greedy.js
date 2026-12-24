function isPossible(nums) {
    const unused = new Map();
    const runsEnding = new Map();  // how many runs end at each value; every one already has three numbers
    const get = (counts, value) => counts.get(value) || 0;
    const add = (counts, value, change) => counts.set(value, get(counts, value) + change);
    for (const x of nums) add(unused, x, 1);
    for (const x of nums) {
        const left = get(unused, x);
        if (left === 0) continue;  // every copy is already booked by a run that started earlier
        add(unused, x, -1);
        const before = x - 1;
        let end;
        if (get(runsEnding, before) > 0) {  // join a run
            add(runsEnding, before, -1);
            end = x;
        } else {  // start a run, and book the two numbers it needs
            const middle = x + 1;
            end = x + 2;
            if (get(unused, middle) === 0 || get(unused, end) === 0) return false;
            add(unused, middle, -1);
            add(unused, end, -1);
        }
        add(runsEnding, end, 1);
    }
    return true;
}
