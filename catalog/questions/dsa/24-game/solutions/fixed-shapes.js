function judgePoint24(cards) {
    const signs = "+-*/";
    for (let i = 0; i < 4; i++) {
        for (let j = 0; j < 4; j++) {
            for (let k = 0; k < 4; k++) {
                if (i === j || i === k || j === k) continue;
                // The four positions add up to 6, so the last one is what the first three leave.
                const w = cards[i], x = cards[j], y = cards[k], z = cards[6 - i - j - k];
                for (const op1 of signs) {
                    for (const op2 of signs) {
                        for (const op3 of signs) {
                            // The five ways to bracket four numbers, in order.
                            const shapes = [
                                apply(apply(apply(w, op1, x), op2, y), op3, z),
                                apply(apply(w, op1, apply(x, op2, y)), op3, z),
                                apply(apply(w, op1, x), op2, apply(y, op3, z)),
                                apply(w, op1, apply(apply(x, op2, y), op3, z)),
                                apply(w, op1, apply(x, op2, apply(y, op3, z))),
                            ];
                            for (const value of shapes) {
                                if (Math.abs(value - 24) < 1e-6) return true;
                            }
                        }
                    }
                }
            }
        }
    }
    return false;
}

function apply(left, op, right) {
    if (op === "+") return left + right;
    if (op === "-") return left - right;
    if (op === "*") return left * right;
    // Dividing by zero gives "not a number", which stays that way and never equals 24.
    if (Math.abs(right) < 1e-9) return NaN;
    return left / right;
}
