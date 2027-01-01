function minimumPushes(word) {
    let total = 0;
    for (let i = 0; i < word.length; i++) {
        // Every eight letters before this one fill a whole row of places.
        const fullRows = Math.floor(i / 8);
        const pushes = fullRows + 1;
        total += pushes;
    }
    return total;
}
