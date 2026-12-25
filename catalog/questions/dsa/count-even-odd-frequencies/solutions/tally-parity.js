function countEvenOddFrequencies(arr) {
    const tallies = new Map();
    for (const value of arr) {
        const tally = (tallies.get(value) || 0) + 1;
        tallies.set(value, tally);
    }
    let odd = 0;
    for (const tally of tallies.values()) {
        if (tally % 2 === 1) odd++;
    }
    return [odd, tallies.size - odd]; // every tally that isn't odd is even
}
