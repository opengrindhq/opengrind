function countSurvivors(asteroids, lefts, rights) {
    const out = [];
    for (let k = 0; k < lefts.length; k++) {
        const stack = [];
        for (let i = lefts[k]; i <= rights[k]; i++) {
            const x = asteroids[i];
            let alive = true;
            while (alive && x < 0 && stack.length > 0 && stack[stack.length - 1] > 0) {
                const top = stack[stack.length - 1];
                if (top < -x) {
                    stack.pop();
                } else if (top === -x) {
                    stack.pop();
                    alive = false;
                } else {
                    alive = false;
                }
            }
            if (alive) stack.push(x);
        }
        out.push(stack.length);
    }
    return out;
}
