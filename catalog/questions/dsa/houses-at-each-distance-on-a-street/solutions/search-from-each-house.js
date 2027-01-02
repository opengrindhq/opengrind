function countPairsByDistance(n, x, y) {
    const streets = Array.from({ length: n + 1 }, () => []);
    for (let house = 1; house < n; house++) {
        streets[house].push(house + 1);
        streets[house + 1].push(house);
    }
    streets[x].push(y);
    streets[y].push(x);
    const counts = new Array(n).fill(0);
    for (let start = 1; start <= n; start++) {
        const steps = new Array(n + 1).fill(-1); // -1 means not reached yet
        steps[start] = 0;
        const line = [start];
        let i = 0;
        while (i < line.length) {
            const here = line[i];
            i++;
            for (const near of streets[here]) {
                if (steps[near] === -1) {
                    steps[near] = steps[here] + 1;
                    counts[steps[near] - 1]++;
                    line.push(near);
                }
            }
        }
    }
    return counts;
}
