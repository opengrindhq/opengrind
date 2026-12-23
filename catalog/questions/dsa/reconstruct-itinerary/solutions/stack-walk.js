function findItinerary(tickets) {
    const sorted = [...tickets].sort((a, b) => (a[0] === b[0] ? (a[1] < b[1] ? 1 : a[1] > b[1] ? -1 : 0) : (a[0] < b[0] ? 1 : -1)));
    const graph = new Map();
    for (const [from, to] of sorted) {
        if (!graph.has(from)) {
            graph.set(from, []);
        }
        graph.get(from).push(to);
    }
    const stack = ["JFK"];
    const route = [];
    while (stack.length > 0) {
        const top = stack[stack.length - 1];
        const options = graph.get(top);
        if (options && options.length > 0) {
            stack.push(options.pop());
        } else {
            // No ticket left: everything after this stop is already recorded.
            route.push(stack.pop());
        }
    }
    return route.reverse();
}
