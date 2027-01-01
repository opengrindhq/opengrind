function countUnlockingPermutations(complexity) {
    const MOD = 1000000007;
    const n = complexity.length;
    const order = [0]; // unlocked so far, in order
    let finished = 0;

    function unlock(locked) {
        if (locked === 0) {
            const number = finished + 1; // which finished order this is
            finished = number;
            return;
        }
        for (let i = 1; i < n; i++) {
            if (order.includes(i)) continue;
            let canOpen = false;
            for (const j of order) {
                if (j < i && complexity[j] < complexity[i]) {
                    canOpen = true;
                    break;
                }
            }
            if (canOpen) {
                order.push(i);
                unlock(locked - 1);
                order.pop();
            }
        }
    }

    unlock(n - 1);
    return finished % MOD;
}
