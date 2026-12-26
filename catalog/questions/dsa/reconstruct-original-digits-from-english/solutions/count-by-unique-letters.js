// The letter that settles each digit, from zero to nine.
const LETTER = 'zowhufxsgi';
// The other digits whose words use that same letter.
const OTHERS = [[], [0, 2, 4], [], [8], [], [4], [], [6], [], [5, 6, 8]];
// Every digit comes after its OTHERS, so their counts are known when it needs them.
const ORDER = [0, 2, 4, 6, 8, 1, 3, 5, 7, 9];

function originalDigits(s) {
    const letters = new Array(26).fill(0);
    for (const ch of s) letters[ch.charCodeAt(0) - 97]++;
    const count = new Array(10).fill(0);
    for (const digit of ORDER) {
        const letter = LETTER[digit];
        const others = OTHERS[digit];
        const total = letters[letter.charCodeAt(0) - 97];
        let taken = 0; // how many of this letter the other words use
        for (const other of others) taken += count[other];
        count[digit] = total - taken;
    }
    let out = '';
    for (let digit = 0; digit < 10; digit++) out += String(digit).repeat(count[digit]);
    return out;
}
