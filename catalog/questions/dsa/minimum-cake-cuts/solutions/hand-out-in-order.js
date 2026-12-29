function minCuts(cakes, people) {
    // Measure each cake as `people` slices, so each person gets `cakes` slices.
    let cuts = 0;
    let into = 0; // how many slices into a cake the last share ended
    for (let person = 1; person <= people; person++) {
        into = (into + cakes) % people;
        if (into !== 0) {
            cuts++;
        }
    }
    return cuts;
}
