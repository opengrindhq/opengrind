function memLeak(memory1, memory2) {
    let second = 1;
    while (Math.max(memory1, memory2) >= second) {
        if (memory1 >= memory2) {
            memory1 -= second;
        } else {
            memory2 -= second;
        }
        second++;
    }
    return [second, memory1, memory2];
}
