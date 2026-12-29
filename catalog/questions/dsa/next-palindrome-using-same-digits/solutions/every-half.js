// rest is kept in rising order, so the halves come out from smallest to largest
function build(front, rest, halves) {
    if (rest.length === 0) {
        halves.push(front);
        return;
    }
    for (let k = 0; k < rest.length; k++) {
        if (k > 0 && rest[k] === rest[k - 1]) continue;
        build(front + rest[k], rest.slice(0, k) + rest.slice(k + 1), halves);
    }
}

function nextPalindrome(s) {
    const n = s.length;
    const m = Math.floor(n / 2);
    const middle = n % 2 === 1 ? s[m] : '';
    const halves = [];
    build('', s.slice(0, m).split('').sort().join(''), halves);
    for (const half of halves) {
        const made = half + middle + half.split('').reverse().join('');
        if (made > s) return made;
    }
    return '';
}
