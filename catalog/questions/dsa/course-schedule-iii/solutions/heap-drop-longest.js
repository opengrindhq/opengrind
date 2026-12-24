function scheduleCourse(courses) {
    courses.sort((a, b) => a[1] - b[1]);
    // A max-heap of durations, kept in a plain array.
    const taken = [];
    const push = (value) => {
        taken.push(value);
        let i = taken.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (taken[parent] >= taken[i]) break;
            [taken[parent], taken[i]] = [taken[i], taken[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = taken[0];
        const last = taken.pop();
        if (taken.length > 0) {
            taken[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1, right = left + 1;
                let big = i;
                if (left < taken.length && taken[left] > taken[big]) big = left;
                if (right < taken.length && taken[right] > taken[big]) big = right;
                if (big === i) break;
                [taken[big], taken[i]] = [taken[i], taken[big]];
                i = big;
            }
        }
        return top;
    };
    let total = 0; // days used by the courses taken
    for (const [duration, lastDay] of courses) {
        push(duration);
        const needed = total + duration;
        total = needed;
        if (needed > lastDay) {
            const longest = pop(); // may be the course just added
            total = needed - longest;
        }
    }
    return taken.length;
}
