function longestSubstringWithAtMostKNormal(s, isNormal, k) {
    let best = 0;
    for (let start = 0; start < s.length; start++) {
        let normals = 0;
        for (let end = start; end < s.length; end++) {
            if (isNormal[end]) {
                normals++;
                if (normals > k) break;
            }
            const length = end - start + 1;
            best = Math.max(best, length);
        }
    }
    return best;
}
