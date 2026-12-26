function postfixToPrefix(expr) {
    const pieces = [];
    for (const ch of expr) {
        if (ch >= 'a' && ch <= 'z') {
            pieces.push(ch);
        } else {
            const right = pieces.pop();
            const left = pieces.pop();
            pieces.push(ch + left + right);
        }
    }
    return pieces[pieces.length - 1];
}
