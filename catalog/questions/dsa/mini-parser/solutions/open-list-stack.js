function deserialize(s) {
    if (s[0] !== '[') return new NestedInteger(parseInt(s, 10));
    const stack = [];
    let result = null;
    let num = '';
    for (const ch of s) {
        if (ch === '[') {
            stack.push(new NestedInteger());
        } else if (ch === ']' || ch === ',') {
            if (num !== '') {
                stack[stack.length - 1].add(new NestedInteger(parseInt(num, 10)));
                num = '';
            }
            if (ch === ']') {
                const done = stack.pop();
                if (stack.length === 0) result = done;
                else stack[stack.length - 1].add(done);
            }
        } else {
            num += ch;
        }
    }
    return result;
}
