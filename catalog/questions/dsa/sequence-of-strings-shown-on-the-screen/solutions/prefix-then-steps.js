function stringSequence(target) {
    const out = [];
    for (let i = 0; i < target.length; i++) {
        const prefix = target.slice(0, i);
        const steps = target.charCodeAt(i) - 97;
        const presses = 1 + steps;  // one Key 1 press, then one Key 2 press for each step
        for (let j = 0; j < presses; j++) {
            const last = String.fromCharCode(97 + j);
            const screen = prefix + last;
            out.push(screen);
        }
    }
    return out;
}
