function countBalls(lowLimit, highLimit) {
    const balls = highLimit - lowLimit + 1;
    let placed = 0;
    let best = 0;
    let box = 0;
    while (placed < balls) {
        box++;
        const inside = [];
        for (let ball = lowLimit; ball <= highLimit; ball++) {
            let total = 0;
            for (let number = ball; number > 0; number = Math.floor(number / 10)) {
                total += number % 10;
            }
            if (total === box) inside.push(ball);
        }
        const count = inside.length;
        placed += count;
        best = Math.max(best, count);
    }
    return best;
}
