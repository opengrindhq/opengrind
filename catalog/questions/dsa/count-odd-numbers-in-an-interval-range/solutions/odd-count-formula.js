function countOdds(low, high) {
    // Odd numbers from 0 up to x are (x + 1) / 2. Take that up to high, and remove the ones up to low - 1.
    return Math.floor((high + 1) / 2) - Math.floor(low / 2);
}
