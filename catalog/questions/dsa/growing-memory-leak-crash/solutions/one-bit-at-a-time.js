function memLeak(memory1, memory2) {
    let second = 1;
    while (Math.max(memory1, memory2) >= second) {
        const stick = memory1 >= memory2 ? 1 : 2;
        let taken = 0;
        while (taken < second) {
            if (stick === 1) {
                memory1--;
            } else {
                memory2--;
            }
            taken++;
        }
        second++;
    }
    return [second, memory1, memory2];
}
