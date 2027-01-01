function countCombinations(wheels) {
    let ways = 0;
    for (let fours = 0; fours <= Math.floor(wheels / 4); fours++) {
        const used = 4 * fours;
        const left = wheels - used;
        const twos = Math.floor(left / 2);
        const spare = left - 2 * twos;
        if (spare === 0) ways++;
    }
    return ways;
}
