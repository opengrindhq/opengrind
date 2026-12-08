function countBalls(lowLimit, highLimit) {
    const boxes = new Array(64).fill(0);
    let best = 0;
    for (let ball = lowLimit; ball <= highLimit; ball++) {
        let total = 0;
        for (let number = ball; number > 0; number = Math.floor(number / 10)) {
            total += number % 10;
        }
        boxes[total]++;
        best = Math.max(best, boxes[total]);
    }
    return best;
}
