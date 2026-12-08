function shortestPalindrome(s) {
    // The separator is not a letter, so no match can run across the join.
    const t = s + "#" + [...s].reverse().join("");
    const n = t.length;
    const fail = new Array(n).fill(0);
    let k = 0;
    for (let i = 1; i < n; i++) {
        while (k > 0 && t[i] !== t[k]) k = fail[k - 1];
        if (t[i] === t[k]) k++;
        fail[i] = k;
    }
    // k letters of s form a palindrome at the front; mirror the leftover tail onto the front.
    return [...s.slice(k)].reverse().join("") + s;
}
