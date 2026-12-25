function equationsPossible(equations) {
    const parent = Array.from({ length: 26 }, (_, i) => i);
    const find = (letter) => {
        while (parent[letter] !== letter) {
            parent[letter] = parent[parent[letter]]; // halve the path as we go
            letter = parent[letter];
        }
        return letter;
    };
    for (const eq of equations) {
        if (eq[1] === '=') {
            const x = eq.charCodeAt(0) - 97, y = eq.charCodeAt(3) - 97;
            const rootX = find(x), rootY = find(y);
            parent[rootX] = rootY;
        }
    }
    for (const eq of equations) {
        if (eq[1] === '!') {
            const x = eq.charCodeAt(0) - 97, y = eq.charCodeAt(3) - 97;
            const rootX = find(x), rootY = find(y);
            if (rootX === rootY) return false;
        }
    }
    return true;
}
