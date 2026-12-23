function mySqrt(x) {
    let root = 0;
    while (true) {
        const guess = root + 1;
        const square = guess * guess;
        if (square > x) {
            return root;
        }
        root = guess;
    }
}
