function minSwaps(a, b) {
    const position = new Map();
    a.forEach((value, i) => position.set(value, i));
    const target = b.map(value => position.get(value));
    const visited = new Array(b.length).fill(false);
    let cycles = 0;
    for (let start = 0; start < b.length; start++) {
        if (visited[start]) continue;
        cycles++;
        let i = start;
        while (!visited[i]) {
            visited[i] = true;
            i = target[i];
        }
    }
    return b.length - cycles;
}
