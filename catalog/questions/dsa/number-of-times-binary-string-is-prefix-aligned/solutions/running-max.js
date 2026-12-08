function numTimesAllBlue(flips) {
    let highest = 0, count = 0;
    for (let step = 1; step <= flips.length; step++) {
        highest = Math.max(highest, flips[step - 1]);
        if (highest === step) count++;
    }
    return count;
}
