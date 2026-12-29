function kthNode(values, cycleStart, steps) {
    const last = values.length - 1;
    let node = 0;
    for (let taken = 1; taken <= steps; taken++) {
        // The last node's link leads back to the start of the loop.
        node = node === last ? cycleStart : node + 1;
    }
    return values[node];
}
