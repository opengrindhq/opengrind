function rangeMin(finish_times, queries) {
    const answers = [];
    for (const [left, right] of queries) {
        let best = finish_times[left];
        for (let i = left; i <= right; i++) best = Math.min(best, finish_times[i]);
        answers.push(best);
    }
    return answers;
}
