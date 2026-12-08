function reverseSquareEvenDigits(n) {
    const rev = String(n).split('').reverse().join('');
    const r = Number(rev);
    const s = String(r * r);
    return s.split('').filter(c => '02468'.includes(c)).join(' ');
}
