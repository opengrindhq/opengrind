function minRepairCost(s, t) {
    const n = s.length;
    const sVowel = [...s].map((letter) => 'aeiou'.includes(letter));
    const tVowel = [...t].map((letter) => 'aeiou'.includes(letter));
    const repaired = [...s];
    const cost = new Array(n).fill(-1); // cost[i]: what replacing s[i] costs, -1 while it waits for a partner
    const used = new Array(n).fill(false); // used[j]: a letter of s already turns into t[j]
    let total = 0;
    for (let price = 0; price < 3; price++) { // equal letters, then a vowel with a consonant, then the rest
        for (let i = 0; i < n; i++) {
            if (cost[i] !== -1) continue;
            let partner = -1;
            for (let j = 0; j < n; j++) {
                if (used[j]) continue;
                const pairCost = s[i] === t[j] ? 0 : sVowel[i] !== tVowel[j] ? 1 : 2;
                if (pairCost === price) {
                    partner = j;
                    break;
                }
            }
            if (partner >= 0) {
                used[partner] = true;
                repaired[i] = t[partner];
                cost[i] = price;
                total += price;
            }
        }
    }
    return total;
}
