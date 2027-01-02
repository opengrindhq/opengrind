function splitTeamsEqually(numbers) {
    const result = [];
    for (const n of numbers) {
        const byTwo = n % 2;    // 0 when doubling the odd divisors gives divisors of n
        const byFour = n % 4;   // 0 when doubling them a second time does too
        result.push(byTwo === 0 && byFour !== 0);
    }
    return result;
}
