function minOperations(boxes) {
    const n = boxes.length;
    let total = 0;
    let startCost = 0;
    for (let i = 0; i < n; i++) {
        if (boxes[i] === "1") {
            total++;
            startCost += i;
        }
    }
    const answer = [startCost];
    let left = 0;
    for (let i = 1; i < n; i++) {
        if (boxes[i - 1] === "1") left++;
        const right = total - left;
        answer.push(answer[answer.length - 1] + left - right);
    }
    return answer;
}
