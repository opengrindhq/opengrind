function assignTasks(servers, tasks) {
    // A binary min-heap ordered by the given less-than test.
    const makeHeap = (less) => {
        const items = [];
        return {
            size: () => items.length,
            top: () => items[0],
            push(item) {
                items.push(item);
                let i = items.length - 1;
                while (i > 0) {
                    const parent = (i - 1) >> 1;
                    if (!less(items[i], items[parent])) break;
                    [items[i], items[parent]] = [items[parent], items[i]];
                    i = parent;
                }
            },
            pop() {
                const top = items[0];
                const last = items.pop();
                if (items.length > 0) {
                    items[0] = last;
                    let i = 0;
                    for (;;) {
                        const left = 2 * i + 1;
                        const right = left + 1;
                        let smallest = i;
                        if (left < items.length && less(items[left], items[smallest])) smallest = left;
                        if (right < items.length && less(items[right], items[smallest])) smallest = right;
                        if (smallest === i) break;
                        [items[i], items[smallest]] = [items[smallest], items[i]];
                        i = smallest;
                    }
                }
                return top;
            },
        };
    };

    // Free servers as [weight, index]; busy servers as [second free again, index].
    const free = makeHeap((a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]));
    const busy = makeHeap((a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]));
    for (let i = 0; i < servers.length; i++) free.push([servers[i], i]);
    const answers = [];
    let now = 0;
    for (let j = 0; j < tasks.length; j++) {
        now = Math.max(now, j); // the task arrives at second j, or later if it waited
        if (free.size() === 0) now = Math.max(now, busy.top()[0]);
        while (busy.size() > 0 && busy.top()[0] <= now) {
            const [, done] = busy.pop();
            free.push([servers[done], done]);
        }
        const [, server] = free.pop();
        const finish = now + tasks[j];
        busy.push([finish, server]);
        answers.push(server);
    }
    return answers;
}
