function largestOfThree(a, b, c) {
    const numbers = [a, b, c];
    let best = numbers[0];
    for (let i = 1; i < 3; i++) {
        if (numbers[i] > best) best = numbers[i];
    }
    return best;
}
