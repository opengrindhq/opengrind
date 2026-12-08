function winningTeam(outcomes) {
    let winsA = 0, winsB = 0;
    for (const outcome of outcomes) {
        if (outcome === 'A') winsA++;
        else winsB++;
    }
    return winsA > winsB ? 'A' : 'B';
}
