function separateDigits(nums) {
    const answer = [];
    for (const x of nums) {
        const text = String(x);
        for (const c of text) {
            answer.push(Number(c));
        }
    }
    return answer;
}
