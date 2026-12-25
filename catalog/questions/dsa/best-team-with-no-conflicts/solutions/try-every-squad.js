function bestTeamScore(scores, ages) {
    const n = scores.length;
    let best = 0;
    // Each bit of mask says whether that player is in the squad.
    for (let mask = 1; mask < 2 ** n; mask++) {
        const squad = [...scores.keys()].filter((i) => Math.floor(mask / 2 ** i) % 2 === 1);
        const clash = squad.some((i) => squad.some((j) => ages[i] < ages[j] && scores[i] > scores[j]));
        if (clash) continue;
        const total = squad.reduce((sum, i) => sum + scores[i], 0);
        best = Math.max(best, total);
    }
    return best;
}
