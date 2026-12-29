function countOnes(n, queries) {
    const value = new Array(n + 1).fill(0);
    for (const q of queries) {
        const stack = [q];
        while (stack.length > 0) {
            const v = stack.pop();
            value[v] ^= 1;
            for (const c of [2 * v, 2 * v + 1]) {
                if (c <= n) stack.push(c);
            }
        }
    }
    return value.reduce((total, x) => total + x, 0);
}
