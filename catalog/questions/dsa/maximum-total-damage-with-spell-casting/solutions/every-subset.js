function maximumTotalDamage(power) {
    const groupTotal = new Map(); // equal damages never clash, so they are cast together
    for (const p of power) groupTotal.set(p, (groupTotal.get(p) || 0) + p);
    const values = [...groupTotal.keys()].sort((a, b) => a - b);
    let best = 0;
    for (let mask = 0; mask < 2 ** values.length; mask++) {
        const chosen = values.filter((_, i) => Math.floor(mask / 2 ** i) % 2 === 1);
        const total = chosen.reduce((sum, v) => sum + groupTotal.get(v), 0);
        // Two chosen damages one or two apart clash.
        const clash = chosen.some((v, i) => i > 0 && v - chosen[i - 1] < 3);
        if (!clash) best = Math.max(best, total);
    }
    return best;
}
