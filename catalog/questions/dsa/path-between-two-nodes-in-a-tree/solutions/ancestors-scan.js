function pathBetween(parent, n1, n2) {
    const ancestors = [];
    for (let x = n1; x !== -1; x = parent[x]) ancestors.push(x);
    const below = [];
    let y = n2;
    while (!ancestors.includes(y)) {
        below.push(y);
        y = parent[y];
    }
    const up = ancestors.slice(0, ancestors.indexOf(y) + 1);
    return up.concat(below.reverse());
}
