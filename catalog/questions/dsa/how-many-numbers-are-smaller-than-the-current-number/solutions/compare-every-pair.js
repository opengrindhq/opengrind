function smallerNumbersThanCurrent(nums) {
    const answer = [];
    for (const x of nums) {
        let smaller = 0;
        for (const y of nums) {
            if (y < x) {
                smaller++;
            }
        }
        answer.push(smaller);
    }
    return answer;
}
