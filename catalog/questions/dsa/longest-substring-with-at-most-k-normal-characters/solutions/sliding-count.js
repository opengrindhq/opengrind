function longestSubstringWithAtMostKNormal(s, isNormal, k) {
    let left = 0, normals = 0, best = 0;
    for (let right = 0; right < s.length; right++) {
        if (isNormal[right]) normals++;
        while (normals > k) {
            if (isNormal[left]) normals--;
            left++;
        }
        const length = right - left + 1;
        best = Math.max(best, length);
    }
    return best;
}
