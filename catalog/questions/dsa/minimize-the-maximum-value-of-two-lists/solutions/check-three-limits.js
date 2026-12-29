function minimizeSet(divisor1, divisor2, uniqueCnt1, uniqueCnt2) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    const lcm = (divisor1 / gcd(divisor1, divisor2)) * divisor2;
    const needed = uniqueCnt1 + uniqueCnt2;
    let lo = 1, hi = 2 * needed;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const first = mid - Math.floor(mid / divisor1);   // numbers up to mid that list 1 can hold
        const second = mid - Math.floor(mid / divisor2);  // numbers up to mid that list 2 can hold
        const together = mid - Math.floor(mid / lcm);     // numbers up to mid that at least one list can hold
        if (first >= uniqueCnt1 && second >= uniqueCnt2 && together >= needed) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
