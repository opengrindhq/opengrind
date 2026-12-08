function pathBetween(parent, n1, n2) {
    let depth1 = 0, depth2 = 0;
    for (let x = n1; parent[x] !== -1; x = parent[x]) depth1++;
    for (let y = n2; parent[y] !== -1; y = parent[y]) depth2++;
    let a = n1, b = n2;
    const left = [], right = [];
    while (depth1 > depth2) { left.push(a); a = parent[a]; depth1--; }
    while (depth2 > depth1) { right.push(b); b = parent[b]; depth2--; }
    while (a !== b) { left.push(a); right.push(b); a = parent[a]; b = parent[b]; }
    left.push(a);
    return left.concat(right.reverse());
}
