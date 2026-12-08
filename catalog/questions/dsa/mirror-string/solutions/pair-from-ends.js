function isMirror(s) {
    const mirror = "AHIMOTUVWXY";
    let left = 0, right = s.length - 1;
    while (left <= right) {
        if (!mirror.includes(s[left]) || s[left] !== s[right]) return false;
        left++;
        right--;
    }
    return true;
}
