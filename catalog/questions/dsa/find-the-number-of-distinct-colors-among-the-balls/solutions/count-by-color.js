function queryResults(limit, queries) {
    const colorOf = new Map();       // ball -> the color it wears now
    const ballsWearing = new Map();  // color -> how many balls wear it now
    const result = [];
    for (const [ball, color] of queries) {
        const old = colorOf.get(ball);
        if (old !== undefined) {
            const left = ballsWearing.get(old) - 1;
            if (left === 0) {
                ballsWearing.delete(old);
            } else {
                ballsWearing.set(old, left);
            }
        }
        colorOf.set(ball, color);
        ballsWearing.set(color, (ballsWearing.get(color) || 0) + 1);
        result.push(ballsWearing.size);
    }
    return result;
}
