function numTimesAllBlue(flips) {
    let highest = 0, count = 0;
    for (let step = 1; step <= flips.length; step++) {
        const position = flips[step - 1];
        highest = Math.max(highest, position);
        // The first `step` bits are all on exactly when the largest position is `step`.
        if (highest === step) count++;
    }
    return count;
}
