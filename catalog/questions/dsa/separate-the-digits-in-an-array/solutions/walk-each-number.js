function separateDigits(nums) {
    const answer = [];
    for (const x of nums) {
        for (const c of String(x)) {
            answer.push(Number(c));
        }
    }
    return answer;
}
