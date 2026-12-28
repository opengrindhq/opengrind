function countSurvivors(fishes) {
    let count = 1; // nothing is left of the first fish, so nothing can eat it
    let last = fishes[0]; // the size of the last survivor so far
    for (let i = 1; i < fishes.length; i++) {
        const size = fishes[i];
        if (last > size) continue; // the last survivor eats this fish and stays where it is
        last = size;
        count++;
    }
    return count;
}
