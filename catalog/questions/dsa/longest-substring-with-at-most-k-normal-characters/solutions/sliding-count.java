class Solution {
    public int longestSubstringWithAtMostKNormal(String s, boolean[] isNormal, int k) {
        int left = 0, normals = 0, best = 0;
        for (int right = 0; right < s.length(); right++) {
            if (isNormal[right]) normals++;
            while (normals > k) {
                if (isNormal[left]) normals--;
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
