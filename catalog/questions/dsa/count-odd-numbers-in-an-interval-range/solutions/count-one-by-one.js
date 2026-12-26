function countOdds(low, high) {
    let count = 0;
    for (let number = low; number <= high; number++) {
        if (number % 2 === 1) {
            count++;
        }
    }
    return count;
}
