function winningTeam(outcomes) {
    const games = outcomes.length;
    const cancelled = new Array(games).fill(false);
    for (let i = 0; i < games; i++) {
        const outcome = outcomes[i];
        let partner = 0;
        if (outcome === 'A') {
            // Find the first win of Team B that is not cancelled yet.
            while (partner < games && (outcomes[partner] === 'A' || cancelled[partner])) partner++;
            if (partner === games) return 'A';
            cancelled[partner] = true;
        }
    }
    return 'B';
}
