function reverseStrings(strings) {
    const result = [];
    for (const s of strings) {
        const stack = [];
        for (const c of s) stack.push(c);
        let out = "";
        while (stack.length > 0) out += stack.pop();
        result.push(out);
    }
    return result;
}
