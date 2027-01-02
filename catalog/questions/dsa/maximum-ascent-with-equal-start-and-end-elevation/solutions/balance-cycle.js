function maxAscent(days, up, down) {
    let a = up, b = down;
    while (b > 0) [a, b] = [b, a % b];
    const g = a; // the greatest common divisor
    const ups = down / g;   // ascending days in one block
    const downs = up / g;   // descending days in one block
    const blockDays = ups + downs;
    const blockGain = ups * up;
    const blocks = Math.floor(days / blockDays);
    const total = blocks * blockGain;
    return total;
}
