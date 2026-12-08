function moveAndRead(values, queries) {
    const arr = [...values];
    const answers = [];
    for (const q of queries) {
        if (q[0] === 1) {
            arr.splice(arr.indexOf(q[1]), 1);
            arr.splice(arr.indexOf(q[2]), 0, q[1]);
        } else {
            answers.push(arr[q[1]]);
        }
    }
    return answers;
}
