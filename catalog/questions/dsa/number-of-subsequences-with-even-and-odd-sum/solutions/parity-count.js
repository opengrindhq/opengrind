function countEvenOddSums(arr) {
    const MOD = 1000000007;
    const hasOdd = arr.some(x => x % 2 !== 0);
    const e = hasOdd ? arr.length - 1 : arr.length;
    let p = 1;
    for (let i = 0; i < e; i++) p = (p * 2) % MOD;
    const even = (p - 1 + MOD) % MOD;
    if (!hasOdd) return [even, 0];
    return [even, p];
}
