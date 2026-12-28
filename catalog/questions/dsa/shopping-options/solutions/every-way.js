function countOptions(pants, shirts, shoes, skirts, budget) {
    let ways = 0;
    for (const p of pants)
        for (const s of shirts)
            for (const h of shoes)
                for (const k of skirts) {
                    const total = p + s + h + k;
                    if (total <= budget) ways++;
                }
    return ways;
}
