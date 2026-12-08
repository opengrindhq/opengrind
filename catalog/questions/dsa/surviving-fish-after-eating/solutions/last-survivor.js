function countSurvivors(fishes) {
    let count = 1;
    let last = fishes[0];
    for (let i = 1; i < fishes.length; i++) {
        if (last > fishes[i]) continue;
        last = fishes[i];
        count++;
    }
    return count;
}
