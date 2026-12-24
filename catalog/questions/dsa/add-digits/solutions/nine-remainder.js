function addDigits(num) {
    if (num === 0) return 0;
    const column = (num - 1) % 9;
    const answer = 1 + column;
    return answer;
}
