function minimumLength(s) {
    let left = 0, right = s.length - 1;
    while (left < right && s[left] === s[right]) {
        const mark = s[left];
        while (left <= right && s[left] === mark) left++;
        while (left <= right && s[right] === mark) right--;
    }
    return Math.max(0, right - left + 1);
}
