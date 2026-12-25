function bitwiseComplement(n) {
    // 0 is written as a single 0, but the steps below would find no bit to flip.
    if (n === 0) return 1;
    let power = 1;
    while (power <= n) power *= 2;  // the smallest power of two above n
    const mask = power - 1;  // a run of ones, one for each bit of n
    const answer = n ^ mask;
    return answer;
}
