function minFlips(target) {
    let flips = 0;
    let previous = "0"; // s starts as all zeros
    for (const bit of target) {
        if (bit !== previous) {
            flips++;
            previous = bit;
        }
    }
    return flips;
}
