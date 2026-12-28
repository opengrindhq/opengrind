function canBalance(s) {
    const options = '()[]{}';
    const pairs = {'(': ')', '[': ']', '{': '}'};
    const spots = [];
    for (let i = 0; i < s.length; i++) {
        if (s[i] === 'X') spots.push(i);
    }

    const balanced = (t) => {
        const stack = [];
        for (const c of t) {
            if (c in pairs) {
                stack.push(c);
                continue;
            }
            // A closer must match the last bracket still open.
            const opener = stack.length ? stack.pop() : '';
            if (pairs[opener] !== c) return false;
        }
        return stack.length === 0;
    };

    const fills = 6 ** spots.length;
    for (let fill = 0; fill < fills; fill++) {
        // Read the fill as a number in base 6: one digit picks the bracket for each X.
        const t = s.split('');
        let rest = fill;
        for (let i = spots.length - 1; i >= 0; i--) {
            t[spots[i]] = options[rest % 6];
            rest = Math.floor(rest / 6);
        }
        if (balanced(t)) return true;
    }
    return false;
}
