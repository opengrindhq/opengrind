function largestAltitude(gain) {
    let altitude = 0, highest = 0;
    for (const step of gain) {
        altitude += step;
        highest = Math.max(highest, altitude);
    }
    return highest;
}
