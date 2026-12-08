function stringSequence(target) {
    const out = [];
    for (let i = 0; i < target.length; i++) {
        const prefix = target.slice(0, i);
        const steps = target.charCodeAt(i) - 97;
        for (let j = 0; j <= steps; j++) {
            out.push(prefix + String.fromCharCode(97 + j));
        }
    }
    return out;
}
