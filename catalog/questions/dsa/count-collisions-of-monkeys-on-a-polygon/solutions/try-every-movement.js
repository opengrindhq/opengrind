function monkeyMove(n) {
    const MOD = 1000000007;
    let collisions = 0;
    for (let moves = 0; moves < 2 ** n; moves++) {
        // Bit i of moves is 1 when monkey i steps clockwise.
        const clockwise = [], ends = [];
        for (let i = 0; i < n; i++) {
            clockwise.push(Math.floor(moves / 2 ** i) % 2);
            ends.push(clockwise[i] ? (i + 1) % n : (i - 1 + n) % n);
        }
        let crossed = false;
        for (let i = 0; i < n; i++) {
            const after = (i + 1) % n;
            if (clockwise[i] && !clockwise[after]) {
                crossed = true;
                break;
            }
        }
        const corners = new Set(ends).size;
        if (crossed || corners < n) collisions++;
    }
    return collisions % MOD;
}
