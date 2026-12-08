function mctFromLeafValues(arr) {
    // 1000 is larger than any leaf, so it never gets joined.
    const waiting = [1000];
    let result = 0;
    for (const a of arr) {
        while (waiting[waiting.length - 1] <= a) {
            const mid = waiting.pop();
            result += mid * Math.min(waiting[waiting.length - 1], a);
        }
        waiting.push(a);
    }
    while (waiting.length > 2) {
        result += waiting.pop() * waiting[waiting.length - 1];
    }
    return result;
}
