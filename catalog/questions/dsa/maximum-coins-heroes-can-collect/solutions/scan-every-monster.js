function maxCoins(heroes, monsters, coins) {
    const answer = [];
    for (const hero of heroes) {
        let total = 0;
        for (let i = 0; i < monsters.length; i++) {
            const power = monsters[i], reward = coins[i];
            if (power <= hero) total += reward;
        }
        answer.push(total);
    }
    return answer;
}
