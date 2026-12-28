function clearStars(s) {
    const stacks = Array.from({ length: 26 }, () => []);
    const removed = new Array(s.length).fill(false);
    for (let i = 0; i < s.length; i++) {
        if (s[i] === '*') {
            removed[i] = true;
            for (let c = 0; c < 26; c++) {
                if (stacks[c].length > 0) { // the first letter still waiting is the smallest
                    const closest = stacks[c].pop();
                    removed[closest] = true;
                    break;
                }
            }
        } else {
            stacks[s.charCodeAt(i) - 97].push(i);
        }
    }
    let out = '';
    for (let i = 0; i < s.length; i++) {
        if (!removed[i]) out += s[i];
    }
    return out;
}
