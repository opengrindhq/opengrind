function subarrayMedians(arr, starts, ends) {
    const answers = [];
    for (let q = 0; q < starts.length; q++) {
        const start = starts[q], end = ends[q];
        const part = arr.slice(start - 1, end).sort((x, y) => x - y);
        const k = Math.floor((part.length + 1) / 2);
        const median = part[k - 1];
        answers.push(median);
    }
    return answers;
}
