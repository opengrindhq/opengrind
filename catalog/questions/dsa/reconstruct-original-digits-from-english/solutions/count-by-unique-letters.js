function originalDigits(s) {
    const c = new Array(26).fill(0);
    for (const ch of s) c[ch.charCodeAt(0) - 97]++;
    const letter = (x) => c[x.charCodeAt(0) - 97];
    const cnt = new Array(10).fill(0);
    // Zero, two, four, six and eight each have a letter that no other digit word uses.
    cnt[0] = letter('z');
    cnt[2] = letter('w');
    cnt[4] = letter('u');
    cnt[6] = letter('x');
    cnt[8] = letter('g');
    // The rest share letters with those words, so the shared letters come out first.
    cnt[1] = letter('o') - cnt[0] - cnt[2] - cnt[4];
    cnt[3] = letter('h') - cnt[8];
    cnt[5] = letter('f') - cnt[4];
    cnt[7] = letter('s') - cnt[6];
    cnt[9] = letter('i') - cnt[5] - cnt[6] - cnt[8];
    let out = '';
    for (let d = 0; d < 10; d++) out += String(d).repeat(cnt[d]);
    return out;
}
