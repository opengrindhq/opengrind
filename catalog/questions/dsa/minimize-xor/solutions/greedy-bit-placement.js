function minimizeXor(num1, num2) {
    let target = 0;
    let temp = num2;
    while (temp > 0) {
        target += temp & 1;
        temp >>>= 1;
    }

    let x = 0;

    for (let i = 31; i >= 0; i--) {
        if (target > 0 && ((num1 & (1 << i)) !== 0)) {
            x |= (1 << i);
            target--;
        }
    }

    for (let i = 0; i < 32; i++) {
        if (target > 0 && ((x & (1 << i)) === 0)) {
            x |= (1 << i);
            target--;
        }
    }

    return x >>> 0;
}
