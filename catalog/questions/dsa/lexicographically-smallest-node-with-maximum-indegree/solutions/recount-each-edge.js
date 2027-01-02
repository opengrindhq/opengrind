function smallestMaxIndegreeNode(edges) {
    let best = "", bestCount = 0;
    for (const [, target] of edges) {
        let indegree = 0;
        for (const [, end] of edges) { // read every edge again, just for this target
            if (end === target) indegree++;
        }
        if (indegree > bestCount || (indegree === bestCount && target < best)) {
            best = target;
            bestCount = indegree;
        }
    }
    return best;
}
