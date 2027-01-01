function countUnlockingPermutations(complexity) {
    const MOD = 1000000007;
    for (let i = 1; i < complexity.length; i++) {
        if (complexity[i] <= complexity[0]) return 0;
    }
    let result = 1;
    for (let k = 2; k < complexity.length; k++) {
        const after = result; // orders for the others, once one of the k is unlocked
        result = (k * after) % MOD;
    }
    return result;
}
