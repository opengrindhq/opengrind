function minimumSteps(s) {
    const balls = s.split('');
    let steps = 0;
    let swapped = true;
    while (swapped) {
        swapped = false;
        for (let i = 0; i < balls.length - 1; i++) {
            if (balls[i] === '1' && balls[i + 1] === '0') {
                [balls[i], balls[i + 1]] = [balls[i + 1], balls[i]];
                steps++;
                swapped = true;
            }
        }
    }
    return steps;
}
