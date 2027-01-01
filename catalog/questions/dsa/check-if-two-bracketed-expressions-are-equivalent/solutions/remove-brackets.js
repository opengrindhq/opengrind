function checkEquivalent(s1, s2) {
    const first = net(flatten(s1));
    const second = net(flatten(s2));
    return first.every((total, letter) => total === second[letter]);
}

function flatten(expr) {
    while (expr.includes("(")) {
        const start = expr.lastIndexOf("("); // the last bracket to open has no bracket inside it
        const end = expr.indexOf(")", start);
        const inside = withSign(expr.slice(start + 1, end));
        let before = expr.slice(0, start);
        const opened = before.endsWith("-") ? flip(inside) : inside;
        if (before.endsWith("+") || before.endsWith("-")) before = before.slice(0, -1);
        const shorter = before + opened + expr.slice(end + 1);
        expr = shorter;
    }
    return withSign(expr);
}

function withSign(text) {
    return text.startsWith("+") || text.startsWith("-") ? text : "+" + text;
}

function flip(text) {
    let out = "";
    for (const ch of text) {
        if (ch === "+") out += "-";
        else if (ch === "-") out += "+";
        else out += ch;
    }
    return out;
}

function net(flat) {
    const totals = new Array(26).fill(0);
    for (let i = 1; i < flat.length; i += 2) { // a sign, a letter, a sign, a letter
        totals[flat.charCodeAt(i) - 97] += flat[i - 1] === "-" ? -1 : 1;
    }
    return totals;
}
