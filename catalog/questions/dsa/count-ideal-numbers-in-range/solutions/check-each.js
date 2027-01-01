function countIdealNumbersInRange(low, high) {
    let count = 0;
    for (let n = low; n <= high; n++) {
        let m = n;
        while (m % 3 === 0) m /= 3;
        while (m % 5 === 0) m /= 5;
        if (m === 1) count++;
    }
    return count;
}
