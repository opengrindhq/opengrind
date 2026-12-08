function countConfusingNumbers(n) {
    const digits = String(n);
    const length = digits.length;
    const power = [1];
    for (let i = 1; i < 12; i++) power.push(power[i - 1] * 5);

    let turnable = 0;
    for (let size = 1; size < length; size++) turnable += 4 * power[size - 1];
    const valid = [0, 1, 6, 8, 9];
    let allTurnable = true;
    for (let i = 0; i < length; i++) {
        const d = Number(digits[i]);
        let smaller = 0;
        for (const x of valid) {
            if (x < d && !(i === 0 && x === 0)) smaller++;
        }
        turnable += smaller * power[length - i - 1];
        if (!isTurnable(d)) {
            allTurnable = false;
            break;
        }
    }
    if (allTurnable) turnable++;

    let same = 0;
    for (let size = 1; size <= length; size++) {
        for (const text of mirrored(size)) {
            if (text[0] !== "0" && Number(text) <= n) same++;
        }
    }
    return turnable - same;
}

function isTurnable(d) {
    return d === 0 || d === 1 || d === 6 || d === 8 || d === 9;
}

function turn(c) {
    if (c === "6") return "9";
    if (c === "9") return "6";
    return c;
}

// Numbers of this many digits, as text, that read the same after turning.
function mirrored(size) {
    if (size === 0) return [""];
    if (size === 1) return ["0", "1", "8"];
    const inner = mirrored(size - 2);
    const out = [];
    for (const a of ["0", "1", "6", "8", "9"]) {
        for (const middle of inner) {
            out.push(a + middle + turn(a));
        }
    }
    return out;
}
