function largestWindowString(s) {
    const n = s.length;
    // memo[l][r] is the largest string the window l..r can build; "" means not worked out yet.
    const memo = Array.from({ length: n }, () => new Array(n).fill(""));
    const best = (l, r) => {
        if (l > r) return "";
        if (memo[l][r] !== "") return memo[l][r];
        let top = s[l];
        for (let i = l; i <= r; i++) if (s[i] > top) top = s[i];
        let result = "";
        for (let i = l; i <= r; i++) {
            if (s[i] !== top) continue;
            const right = best(i + 1, r);
            const left = best(l, i - 1);
            const rest = right > left ? right : left;
            const candidate = top + rest;
            if (candidate > result) result = candidate;
        }
        memo[l][r] = result;
        return result;
    };
    const answer = best(0, n - 1);
    return answer;
}
