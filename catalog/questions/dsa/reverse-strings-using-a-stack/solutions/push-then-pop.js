function reverseStrings(strings) {
    const result = [];
    for (const s of strings) {
        const stack = [];
        let out = "";
        for (const ch of s) stack.push(ch);
        while (stack.length > 0) out += stack.pop();
        result.push(out);
    }
    return result;
}
