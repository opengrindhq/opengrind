function minimumOneBitOperations(n) {
    let answer = 0;
    for (; n > 0; n >>= 1) answer ^= n;
    return answer;
}
