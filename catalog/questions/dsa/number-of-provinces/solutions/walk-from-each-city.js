function findCircleNum(isConnected) {
    const n = isConnected.length;
    const seen = new Array(n).fill(false);
    let provinces = 0;
    for (let city = 0; city < n; city++) {
        if (seen[city]) continue;
        provinces++;
        seen[city] = true;
        const stack = [city];
        while (stack.length > 0) {
            const current = stack.pop();
            for (let nxt = 0; nxt < n; nxt++) {
                if (isConnected[current][nxt] === 1 && !seen[nxt]) {
                    seen[nxt] = true;
                    stack.push(nxt);
                }
            }
        }
    }
    return provinces;
}
