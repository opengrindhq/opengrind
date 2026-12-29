function completionTimes(starts, durations) {
    const n = starts.length;
    const done = new Array(n).fill(false);
    const finish = new Array(n).fill(0);
    let freeAt = 0;  // when the processor can take another task
    for (let pick = 0; pick < n; pick++) {
        let first = -1;
        for (let i = 0; i < n; i++) {
            // A strict < keeps the task listed first when two arrive together.
            if (!done[i] && (first === -1 || starts[i] < starts[first])) first = i;
        }
        done[first] = true;
        const begin = Math.max(freeAt, starts[first]);
        freeAt = begin + durations[first];
        finish[first] = freeAt;
    }
    return finish;
}
