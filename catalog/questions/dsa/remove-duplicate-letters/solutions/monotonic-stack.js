/**
 * @param {string} s
 * @return {string}
 */
function removeDuplicateLetters(s) {
    const last = {}; // where each letter appears for the last time
    for (let i = 0; i < s.length; i++) {
        last[s[i]] = i;
    }
    const stack = []; // the answer so far
    const onStack = new Set();
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        if (onStack.has(ch)) {
            continue;
        }
        // A bigger letter makes room only if a copy of it is still ahead.
        while (stack.length > 0 && stack[stack.length - 1] > ch && last[stack[stack.length - 1]] > i) {
            const popped = stack.pop();
            onStack.delete(popped);
        }
        stack.push(ch);
        onStack.add(ch);
    }
    return stack.join("");
}
