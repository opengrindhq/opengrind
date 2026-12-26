function maximumPopulation(logs) {
    let bestYear = 1950;
    let best = -1;
    for (let year = 1950; year <= 2050; year++) {
        const alive = logs.filter(([birth, death]) => birth <= year && year < death).length;
        if (alive > best) {
            best = alive;
            bestYear = year;
        }
    }
    return bestYear;
}
