function largestOfThree(a, b, c) {
    const numbers = [a, b, c];
    let answer = a;
    for (let i = 0; i < 3; i++) {
        let beaten = false;
        for (let j = 0; j < 3; j++) {
            if (j !== i && numbers[j] > numbers[i]) {
                beaten = true;
                break;
            }
        }
        if (!beaten) answer = numbers[i];
    }
    return answer;
}
