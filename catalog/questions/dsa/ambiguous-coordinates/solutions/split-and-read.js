function ambiguousCoordinates(s) {
    const digits = s.slice(1, -1);
    const answers = [];
    for (let cut = 1; cut < digits.length; cut++) {
        const xPart = digits.slice(0, cut);
        const yPart = digits.slice(cut);
        const xs = readings(xPart);
        const ys = readings(yPart);
        for (const x of xs) {
            for (const y of ys) {
                answers.push(`(${x}, ${y})`);
            }
        }
    }
    return answers;
}

function readings(part) {
    const found = [];
    let reading = part;
    let frontOk = part === "0" || part[0] !== "0";
    let allowed = frontOk;  // with no point, only the front matters
    if (allowed) {
        found.push(reading);
    }
    for (let point = 1; point < part.length; point++) {
        const whole = part.slice(0, point);
        const frac = part.slice(point);
        reading = `${whole}.${frac}`;
        frontOk = whole === "0" || whole[0] !== "0";
        const endOk = frac[frac.length - 1] !== "0";
        allowed = frontOk && endOk;
        if (allowed) {
            found.push(reading);
        }
    }
    return found;
}
