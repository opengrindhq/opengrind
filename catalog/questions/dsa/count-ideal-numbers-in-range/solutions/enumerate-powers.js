function countIdealNumbersInRange(low, high) {
    let count = 0;
    for (let p3 = 1; p3 <= high; p3 *= 3) {
        for (let v = p3; v <= high; v *= 5) {
            if (v >= low) count++;
        }
    }
    return count;
}
