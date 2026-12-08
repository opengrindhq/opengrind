function distinctCharSubsequences(s) {
    const result = [];
    const used = new Array(26).fill(false);
    const chosen = [];
    function go(start) {
        for (let i = start; i < s.length; i++) {
            const k = s.charCodeAt(i) - 97;
            if (used[k]) continue;
            used[k] = true;
            chosen.push(s[i]);
            result.push(chosen.join(""));
            go(i + 1);
            chosen.pop();
            used[k] = false;
        }
    }
    go(0);
    return result;
}
