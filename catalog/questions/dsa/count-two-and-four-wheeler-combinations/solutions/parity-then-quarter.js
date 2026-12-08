function countCombinations(wheels) {
    if (wheels % 2 !== 0) return 0;
    return Math.floor(wheels / 4) + 1;
}
