function countCombinations(wheels) {
    const spare = wheels % 2;
    if (spare !== 0) return 0;
    const mostFours = Math.floor(wheels / 4);
    const ways = mostFours + 1;
    return ways;
}
