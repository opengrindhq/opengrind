function numOfSubarrays(arr) {
    const MOD = 1000000007;
    let even = 1, odd = 0, answer = 0, parity = 0;
    for (const x of arr) {
        parity ^= x % 2;
        if (parity) {
            answer = (answer + even) % MOD;
            odd++;
        } else {
            answer = (answer + odd) % MOD;
            even++;
        }
    }
    return answer;
}
