function minimumSteps(s) {
    let blacks = 0, steps = 0;
    for (const ball of s) {
        if (ball === '1') blacks++;
        else steps += blacks;
    }
    return steps;
}
