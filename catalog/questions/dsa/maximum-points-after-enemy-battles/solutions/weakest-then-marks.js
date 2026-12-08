function maximumPoints(enemyEnergies, currentEnergy) {
    let weakest = Infinity, total = 0;
    for (const energy of enemyEnergies) {
        weakest = Math.min(weakest, energy);
        total += energy;
    }
    if (currentEnergy < weakest) return 0;
    // The first attack on the weakest enemy is paid for once; all the energy after that buys more attacks on it.
    return Math.floor((currentEnergy + total) / weakest) - 1;
}
