function nearestPalindromic(n) {
    const length = n.length;
    const x = BigInt(n);
    const half = Math.floor((length + 1) / 2);
    // The largest number with one digit fewer, and the smallest palindrome with one digit more.
    const shorter = 10n ** BigInt(length - 1) - 1n;
    const longer = 10n ** BigInt(length) + 1n;
    const candidates = [shorter.toString(), longer.toString()];
    const prefix = BigInt(n.slice(0, half));
    for (let left = prefix - 1n; left <= prefix + 1n; left++) {
        const front = left.toString();
        if (front.length !== half) continue;
        // On an odd length the middle digit is not copied.
        const back = [...front.slice(0, Math.floor(length / 2))].reverse().join("");
        const mirror = front + back;
        candidates.push(mirror);
    }
    let nearest = shorter;
    for (const text of candidates) {
        const candidate = BigInt(text);
        const gap = candidate > x ? candidate - x : x - candidate;
        const bestGap = nearest > x ? nearest - x : x - nearest;
        if (gap === 0n) continue;
        if (gap < bestGap || (gap === bestGap && candidate < nearest)) nearest = candidate;
    }
    return nearest.toString();
}
