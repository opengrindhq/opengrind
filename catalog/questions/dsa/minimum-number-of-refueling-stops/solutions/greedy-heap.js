function minRefuelStops(target, startFuel, stations) {
    // A max-heap of the fuel at the stations passed and not used yet.
    const passed = [];
    const push = (value) => {
        passed.push(value);
        let i = passed.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (passed[parent] >= passed[i]) break;
            [passed[parent], passed[i]] = [passed[i], passed[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = passed[0];
        const last = passed.pop();
        if (passed.length > 0) {
            passed[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1;
                const right = left + 1;
                let biggest = i;
                if (left < passed.length && passed[left] > passed[biggest]) biggest = left;
                if (right < passed.length && passed[right] > passed[biggest]) biggest = right;
                if (biggest === i) break;
                [passed[biggest], passed[i]] = [passed[i], passed[biggest]];
                i = biggest;
            }
        }
        return top;
    };

    let reach = startFuel;
    let stops = 0;
    for (const [pos, amount] of stations.concat([[target, 0]])) {
        while (reach < pos) {
            if (passed.length === 0) return -1;
            const biggest = pop();
            reach += biggest;
            stops++;
        }
        push(amount);
    }
    return stops;
}
