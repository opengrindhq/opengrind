class Solution {
    public int longestSubstringWithAtMostKNormal(String s, boolean[] isNormal, int k) {
        int best = 0;
        for (int start = 0; start < s.length(); start++) {
            int normals = 0;
            for (int end = start; end < s.length(); end++) {
                if (isNormal[end]) {
                    normals++;
                    if (normals > k) break;
                }
                int length = end - start + 1;
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
