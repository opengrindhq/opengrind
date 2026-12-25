function minOperations(boxes) {
    const n = boxes.length;
    const balls = [];
    for (let j = 0; j < n; j++) {
        if (boxes[j] === "1") balls.push(j);
    }
    const answer = [];
    for (let i = 0; i < n; i++) {
        // How far each ball walks to reach box i.
        const walks = balls.map((j) => Math.abs(i - j));
        let cost = 0;
        for (const walk of walks) cost += walk;
        answer.push(cost);
    }
    return answer;
}
