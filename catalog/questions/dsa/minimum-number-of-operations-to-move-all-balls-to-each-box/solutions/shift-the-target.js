function minOperations(boxes) {
    const n = boxes.length;
    let total = 0;
    // Cost for box 0: a ball in box j walks j steps.
    let cost = 0;
    for (let j = 0; j < n; j++) {
        if (boxes[j] === "1") {
            total++;
            cost += j;
        }
    }
    const answer = [cost];
    let left = 0; // balls behind the target
    for (let i = 1; i < n; i++) {
        if (boxes[i - 1] === "1") left++;
        const right = total - left; // balls at box i or ahead of it
        // The target moved from box i - 1 to box i: one more step for each left ball, one fewer for each right ball.
        const change = left - right;
        cost += change;
        answer.push(cost);
    }
    return answer;
}
