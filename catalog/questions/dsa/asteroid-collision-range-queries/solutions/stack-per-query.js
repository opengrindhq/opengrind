function countSurvivors(asteroids, lefts, rights) {
    const out = [];
    for (let k = 0; k < lefts.length; k++) {
        const l = lefts[k], r = rights[k];
        const stack = [];
        for (let i = l; i <= r; i++) {
            const x = asteroids[i];
            const size = Math.abs(x);
            let alive = true;
            while (alive && x < 0 && stack.length > 0 && stack[stack.length - 1] > 0) {
                const top = stack[stack.length - 1];
                if (top < size) {
                    stack.pop();
                } else if (top === size) {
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
