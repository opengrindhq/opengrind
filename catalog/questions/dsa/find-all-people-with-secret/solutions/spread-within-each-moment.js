function findAllPeople(n, meetings, firstPerson) {
    const knows = new Array(n).fill(false);
    knows[0] = true;
    knows[firstPerson] = true;
    const sorted = [...meetings].sort((a, b) => a[2] - b[2]);
    let start = 0;
    while (start < sorted.length) {
        const moment = sorted[start][2];
        let end = start;
        while (end < sorted.length && sorted[end][2] === moment) {
            end++;
        }
        // The meetings at one moment form a graph. The secret spreads from everyone who already knows it.
        const graph = new Map();
        const addEdge = (from, to) => {
            if (!graph.has(from)) {
                graph.set(from, []);
            }
            graph.get(from).push(to);
        };
        for (let i = start; i < end; i++) {
            addEdge(sorted[i][0], sorted[i][1]);
            addEdge(sorted[i][1], sorted[i][0]);
        }
        const stack = [];
        for (const person of graph.keys()) {
            if (knows[person]) {
                stack.push(person);
            }
        }
        while (stack.length > 0) {
            const person = stack.pop();
            for (const other of graph.get(person)) {
                if (!knows[other]) {
                    knows[other] = true;
                    stack.push(other);
                }
            }
        }
        start = end;
    }
    const result = [];
    for (let person = 0; person < n; person++) {
        if (knows[person]) {
            result.push(person);
        }
    }
    return result;
}
