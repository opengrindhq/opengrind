/**
 * @param {string} s
 * @return {string}
 */
function removeDuplicateLetters(s) {
    const last = new Array(26).fill(0);
    for (let i = 0; i < s.length; i++) {
        last[s.charCodeAt(i) - 97] = i;
    }
    const onStack = new Array(26).fill(false);
    const stack = [];
    for (let i = 0; i < s.length; i++) {
        const c = s.charCodeAt(i) - 97;
        if (onStack[c]) {
            continue;
        }
        while (stack.length > 0 && stack[stack.length - 1] > c && last[stack[stack.length - 1]] > i) {
            onStack[stack.pop()] = false;
        }
        stack.push(c);
        onStack[c] = true;
    }
    return stack.map((code) => String.fromCharCode(code + 97)).join("");
}
