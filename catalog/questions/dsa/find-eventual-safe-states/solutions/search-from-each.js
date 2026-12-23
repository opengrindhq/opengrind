/**
 * @param {number[][]} graph
 * @return {number[]}
 */
function eventualSafeNodes(graph) {
    const safe = [];
    for (let start = 0; start < graph.length; start++) {
        const visited = [];
        const loop = findLoop(graph, start, visited);
        if (loop.length === 0) safe.push(start);
    }
    return safe;
}

// Depth-first search over the routes out of start. A route that returns to a node already on it
// has gone round a loop: return that loop's nodes, or an empty list when every route ends.
function findLoop(graph, start, visited) {
    // 0 for a node not visited, 1 while it is on the current route, 2 once all its routes are explored
    const state = new Array(graph.length).fill(0);
    const next = new Array(graph.length).fill(0);  // which of each node's arrows to try next
    state[start] = 1;
    visited.push(start);
    const route = [start];
    while (route.length > 0) {
        const node = route[route.length - 1];
        if (next[node] < graph[node].length) {
            const target = graph[node][next[node]++];
            if (state[target] === 0) {
                state[target] = 1;
                visited.push(target);
                route.push(target);
            } else if (state[target] === 1) {
                return route.slice(route.indexOf(target));
            }
        } else {
            state[node] = 2;
            route.pop();
        }
    }
    return [];
}
