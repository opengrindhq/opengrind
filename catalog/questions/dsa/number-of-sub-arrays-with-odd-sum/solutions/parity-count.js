function numOfSubarrays(arr) {
    const MOD = 1000000007;
    let even = 1, odd = 0, answer = 0, parity = 0;
    for (const x of arr) {
        parity ^= x % 2;
        let found;
        if (parity) {
            found = even;
            odd++;
        } else {
            found = odd;
            even++;
        }
        answer = (answer + found) % MOD;
    }
    return answer;
}
