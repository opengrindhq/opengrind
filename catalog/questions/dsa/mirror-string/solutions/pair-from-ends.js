function isMirror(s) {
    const mirror = "AHIMOTUVWXY"; // the letters that look the same in a mirror
    let left = 0, right = s.length - 1;
    while (left <= right) {
        const first = s[left], last = s[right];
        if (!mirror.includes(first) || first !== last) return false;
        left++;
        right--;
    }
    return true;
}
