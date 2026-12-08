function minimizeSet(divisor1, divisor2, uniqueCnt1, uniqueCnt2) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    const lcm = (divisor1 / gcd(divisor1, divisor2)) * divisor2;
    const feasible = (limit) =>
        limit - Math.floor(limit / divisor1) >= uniqueCnt1 &&
        limit - Math.floor(limit / divisor2) >= uniqueCnt2 &&
        limit - Math.floor(limit / lcm) >= uniqueCnt1 + uniqueCnt2;
    let lo = 1, hi = 2 * (uniqueCnt1 + uniqueCnt2);
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (feasible(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
